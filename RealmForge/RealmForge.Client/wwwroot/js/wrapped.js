// RealmForge Wrapped: the big number of a card counts up from zero as the card comes in (not with reduced motion).
window.rfWrapped = (() => {
    let raf = null;

    function countUp(selector, target, locale) {
        const el = document.querySelector(selector);
        if (raf) cancelAnimationFrame(raf);
        if (!el || !(target > 1) || window.matchMedia('(prefers-reduced-motion: reduce)').matches) return;
        const format = n => Number(n).toLocaleString(locale);
        // It starts when the number fades in (its delay in app.css) and slows down at the end
        const delay = 350, duration = 1200, start = performance.now() + delay;
        el.textContent = format(0);
        const step = now => {
            if (!el.isConnected) return;
            const t = Math.max(0, Math.min(1, (now - start) / duration));
            el.textContent = format(Math.round(target * (1 - Math.pow(1 - t, 3))));
            if (t < 1) raf = requestAnimationFrame(step);
        };
        raf = requestAnimationFrame(step);
    }

    return { countUp };
})();
