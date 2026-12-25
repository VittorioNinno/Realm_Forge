// The guided tour of the tutorial campaign: where the element of a step is on the screen, so the overlay can light it up.
// Null when the element is not on the page (the card then shows in the middle).
window.rfTour = (() => {
    const frame = () => new Promise(resolve => requestAnimationFrame(() => resolve()));

    // A step may name alternatives, "a || b": the first one shown wins (the table on a phone has other buttons). Its
    // rank says which alternative it is, 0 the one the step is about
    function find(selectors) {
        const list = selectors.split('||').map(s => s.trim()).filter(s => s);
        for (let rank = 0; rank < list.length; rank++) {
            for (const el of document.querySelectorAll(list[rank])) {
                const r = el.getBoundingClientRect();
                if (r.width > 0 || r.height > 0) return { el, rank };
            }
        }
        return null;
    }

    // The element, waiting for it: a tab or a panel the step opened renders a moment later, and a quick sheet loads
    // its character first. Until the time is up only the first alternative will do (the panel holding it is there
    // before it); the page is looked at again whenever it changes
    function waitFor(selectors, wait) {
        const first = find(selectors);
        if (first && first.rank === 0) return Promise.resolve(first);
        return new Promise(resolve => {
            let done = false;
            const finish = () => {
                if (done) return;
                done = true;
                observer.disconnect();
                clearTimeout(timer);
                requestAnimationFrame(() => resolve(find(selectors)));
            };
            const observer = new MutationObserver(() => {
                if (find(selectors)?.rank === 0) finish();
            });
            observer.observe(document.body, { childList: true, subtree: true, attributes: true, attributeFilter: ['class', 'style', 'hidden'] });
            const timer = setTimeout(finish, wait);
        });
    }

    // The alternative lit by the step shown now: when a better one shows up later (a slow panel), it is brought into view
    let litRank = 0;
    // When the step was shown: for a few seconds after it, an element that a page still loading pushed out of the window
    // is brought back into view by the follow-up (the page grows while its data comes in)
    let shownAt = 0;

    // The box of the element, cut to the window: the light never goes past its edges
    function box(el) {
        const r = el.getBoundingClientRect();
        const vw = document.documentElement.clientWidth || window.innerWidth;
        const vh = document.documentElement.clientHeight || window.innerHeight;
        const left = Math.max(0, r.left), top = Math.max(0, r.top);
        const right = Math.min(vw, r.right), bottom = Math.min(vh, r.bottom);
        if (right - left < 1 || bottom - top < 1) return null;
        return { x: left, y: top, w: right - left, h: bottom - top, vw, vh };
    }

    // Inside the table: only the boxes that scroll by themselves round the element (the bar of tools on a short
    // screen, the side panel, a quick sheet) are scrolled to it, so the map and the rest of the table never move
    function scrollInside(el) {
        let moved = false;
        for (let box = el.parentElement; box && !box.matches('[data-test=vtt]'); box = box.parentElement) {
            const style = getComputedStyle(box);
            const scrollsY = /(auto|scroll)/.test(style.overflowY) && box.scrollHeight > box.clientHeight;
            const scrollsX = /(auto|scroll)/.test(style.overflowX) && box.scrollWidth > box.clientWidth;
            if (!scrollsY && !scrollsX) continue;
            const r = el.getBoundingClientRect(), b = box.getBoundingClientRect();
            if (scrollsY && (r.top < b.top || r.bottom > b.bottom)) {
                box.scrollTop += r.height > b.height ? r.top - b.top : r.top - b.top - (b.height - r.height) / 2;
                moved = true;
            }
            if (scrollsX && (r.left < b.left || r.right > b.right)) {
                box.scrollLeft += r.left - b.left - (b.width - r.width) / 2;
                moved = true;
            }
        }
        return moved;
    }

    // fresh: a new step. The element is brought into view at once (no smooth scroll: measured while it moved, the light
    // would slide past the edge of a scrolling bar and then jump back), centred in the bar of tabs that scrolls
    // sideways; it is measured only once the scroll has been laid out. The virtual tabletop is never scrolled: its map
    // moves by its own pan and zoom.
    async function rect(selectors, fresh, wait) {
        try {
            // No element: a step told in the middle of the screen
            if (!selectors || !selectors.trim()) return null;
            const found = fresh ? await waitFor(selectors, wait || 1500) : find(selectors);
            if (!found) return null;
            const el = found.el;
            const better = !fresh && found.rank < litRank;
            if (fresh || better) litRank = found.rank;
            if (fresh) shownAt = Date.now();
            if (better) {
                if (el.closest('[data-test=vtt]')) {
                    if (scrollInside(el)) await frame();
                } else {
                    el.scrollIntoView({ inline: 'center', block: 'nearest', behavior: 'instant' });
                    await frame();
                }
            } else if (fresh && !el.closest('[data-test=vtt]')) {
                el.scrollIntoView({ inline: 'center', block: 'nearest', behavior: 'instant' });
                await frame();
                await frame();
            } else if (fresh && scrollInside(el)) {
                await frame();
            }
            let lit = box(el);
            if (!lit && !fresh && Date.now() - shownAt < 6000 && !el.closest('[data-test=vtt]')) {
                el.scrollIntoView({ inline: 'center', block: 'nearest', behavior: 'instant' });
                await frame();
                lit = box(el);
            }
            return lit;
        } catch {
            return null;
        }
    }

    // What a step of the site tour asks the page to open (comma-separated): the side menu of a phone, a group of it.
    // Each action is idempotent and does nothing when the menu is not there
    async function act(actions) {
        const shown = (el) => el && (el.offsetWidth > 0 || el.offsetHeight > 0);
        for (const action of (actions || '').split(',').map(a => a.trim()).filter(a => a)) {
            const burger = document.querySelector('.sb-mobile-btn');
            const closed = document.querySelector('.sb-body.mobile-closed');
            if (action === 'menu-open' && shown(burger) && closed) burger.click();
            if (action === 'menu-close' && shown(burger) && !closed) burger.click();
            // A character wizard that restored a draft opens on a later step: back to the first one (the draft stays)
            if (action === 'wizard-top') {
                // The page may still be coming up: wait for the wizard, then step back until the first step shows
                const until = Date.now() + 5000;
                while (Date.now() < until && !document.querySelector('[data-test=wizard-step-title]')) await new Promise(r => setTimeout(r, 100));
                for (let i = 0; i < 16; i++) {
                    const back = document.querySelector('[data-test=wizard-back]:not([disabled])');
                    if (!back) break;
                    back.click();
                    await new Promise(r => setTimeout(r, 60));
                }
            }
            // A tab of the account page (tab-device, tab-achievements…): the page may still be coming up, so it waits for it
            if (action.startsWith('tab-')) {
                const selector = `[data-test=account-${action}]`;
                const until = Date.now() + 5000;
                while (Date.now() < until && !document.querySelector(selector)) await new Promise(r => setTimeout(r, 100));
                const tab = document.querySelector(selector);
                if (tab && tab.getAttribute('aria-selected') !== 'true') tab.click();
            }
            if (action === 'tools-open' || action === 'compendium-open') {
                const toggle = document.querySelector(`[data-test=nav-${action === 'tools-open' ? 'tools' : 'compendium'}] .rf-nav-group-toggle`);
                if (toggle && toggle.getAttribute('aria-expanded') !== 'true') toggle.click();
            }
        }
    }

    return { rect, act };
})();
