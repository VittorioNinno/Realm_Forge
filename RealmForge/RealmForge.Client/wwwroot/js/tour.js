// The guided tour of the tutorial campaign: where the element of a step is on the screen (scrolled into view first),
// so the overlay can light it up. Null when the element is not on the page.
window.rfTour = (() => {
    function rect(selector, scroll) {
        try {
            const el = document.querySelector(selector);
            if (!el) return null;
            if (scroll) el.scrollIntoView({ block: 'center', inline: 'nearest', behavior: 'smooth' });
            const r = el.getBoundingClientRect();
            if (r.width === 0 && r.height === 0) return null;
            return { x: r.left, y: r.top, w: r.width, h: r.height, vw: window.innerWidth, vh: window.innerHeight };
        } catch {
            return null;
        }
    }
    return { rect };
})();
