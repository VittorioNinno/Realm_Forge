// A bar of tabs that scrolls sideways without its native scrollbar: the wrapper gets "can-left" / "can-right" while
// there are tabs past an edge (the fades and the arrows show), the arrows move it by most of its width, and the mouse
// wheel scrolls it sideways. Nothing is held on the .NET side: the listeners go with the element.
window.rfTabs = (() => {
    const attached = new WeakSet();

    function update(wrap, bar) {
        const max = bar.scrollWidth - bar.clientWidth;
        wrap.classList.toggle('can-left', bar.scrollLeft > 1);
        wrap.classList.toggle('can-right', bar.scrollLeft < max - 1);
    }

    function attach(wrap) {
        if (!wrap || attached.has(wrap)) {
            return;
        }
        const bar = wrap.querySelector('[role=tablist]');
        if (!bar) {
            return;
        }
        attached.add(wrap);
        const refresh = () => update(wrap, bar);
        bar.addEventListener('scroll', refresh, { passive: true });
        new ResizeObserver(refresh).observe(bar);
        new MutationObserver(refresh).observe(bar, { childList: true, subtree: true });

        // The wheel: a vertical turn scrolls the tabs sideways, only while there is room to go that way
        bar.addEventListener('wheel', e => {
            if (bar.scrollWidth <= bar.clientWidth || Math.abs(e.deltaX) > Math.abs(e.deltaY)) {
                return;
            }
            const max = bar.scrollWidth - bar.clientWidth;
            if ((e.deltaY < 0 && bar.scrollLeft <= 0) || (e.deltaY > 0 && bar.scrollLeft >= max)) {
                return;
            }
            e.preventDefault();
            bar.scrollBy({ left: e.deltaY * (e.deltaMode === 1 ? 32 : 1), behavior: 'smooth' });
        }, { passive: false });

        wrap.querySelectorAll('[data-scroll]').forEach(button => button.addEventListener('click', () => {
            const dir = button.dataset.scroll === 'left' ? -1 : 1;
            bar.scrollBy({ left: dir * Math.max(120, bar.clientWidth * 0.7), behavior: 'smooth' });
        }));

        // The selected tab in sight when the bar first shows
        bar.querySelector('[aria-selected=true]')?.scrollIntoView({ inline: 'nearest', block: 'nearest', behavior: 'instant' });
        refresh();
    }

    return { attach };
})();
