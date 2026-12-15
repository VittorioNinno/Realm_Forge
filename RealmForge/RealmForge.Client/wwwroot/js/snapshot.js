// rfSnap: a clean picture of the virtual tabletop's map.
//
// The picture is composed on an offscreen canvas from the layers of the board that belong in it: the map image, the
// grid, the drawings and lights, the tokens (face and name only) and the fog / vision, in the stacking order of the
// page. Nothing of the live page is hidden or changed, so no tool bar, drawer, tooltip, tutorial hint, aim tag, ruler,
// line of fire, ping, hit point ring or condition badge can end up in it, and nothing flickers or has to be restored.
// What is drawn is what the page shows: a player's board holds only what that player may see; for a master the page is
// switched to the players' view first (the caller does that) and this function refuses a board that still shows
// master-only things (hidden tokens, the translucent master fog) when asked for the players' view.
//
// The work is one pass of 2D canvas drawing with no blur or glow (cheap on emulated GPUs), yielding to the page
// between steps. It returns { image, thumb, width, height } (WebP data URLs, JPEG where WebP cannot be encoded) or
// { error }.
window.rfSnap = (() => {
    const MAX_IMAGE = 650000;   // characters of the data URL, as SessionSnapshots.MaxImageLength
    const MAX_THUMB = 60000;

    const yieldFrame = () => new Promise((resolve) => setTimeout(resolve, 0));

    // Computed style properties an SVG layer needs once its stylesheet is gone
    const SVG_PROPS = ['fill', 'fill-opacity', 'stroke', 'stroke-width', 'stroke-opacity', 'stroke-dasharray', 'stroke-linecap',
        'stroke-linejoin', 'opacity', 'mix-blend-mode', 'display', 'visibility'];

    const inline = (source, target) => {
        const style = getComputedStyle(source);
        for (const prop of SVG_PROPS) {
            const value = style.getPropertyValue(prop);
            if (value) target.style.setProperty(prop, value);
        }
        const from = source.children, to = target.children;
        for (let i = 0; i < from.length && i < to.length; i++) inline(from[i], to[i]);
    };

    const loadImage = (src, anonymous) => new Promise((resolve) => {
        const img = new Image();
        if (anonymous) img.crossOrigin = 'anonymous';
        img.onload = () => resolve(img);
        img.onerror = () => resolve(null);
        img.src = src;
    });

    // A layer of the board as an image of the part [x, y, w, h] of the map, drawn at pixels (ow, oh)
    const svgImage = async (svg, x, y, w, h, ow, oh, playerView) => {
        const clone = svg.cloneNode(true);
        inline(svg, clone);
        clone.removeAttribute('class');
        clone.removeAttribute('style');
        clone.setAttribute('xmlns', 'http://www.w3.org/2000/svg');
        clone.setAttribute('viewBox', `${x} ${y} ${w} ${h}`);
        clone.setAttribute('width', ow);
        clone.setAttribute('height', oh);
        clone.setAttribute('overflow', 'hidden');
        // The masters' own fog is a see-through veil; players see it solid. The opacity of the page's player fog is kept.
        const veil = svg.classList.contains('master');
        const opacity = veil ? '1' : getComputedStyle(svg).opacity;
        clone.style.opacity = opacity;
        const xml = new XMLSerializer().serializeToString(clone);
        return loadImage('data:image/svg+xml;charset=utf-8,' + encodeURIComponent(xml), false);
    };

    const roundRect = (ctx, x, y, w, h, r) => {
        ctx.beginPath();
        if (ctx.roundRect) ctx.roundRect(x, y, w, h, r);
        else ctx.rect(x, y, w, h);
    };

    const toDataUrl = (blob) => new Promise((resolve, reject) => {
        const reader = new FileReader();
        reader.onload = () => resolve(reader.result);
        reader.onerror = () => reject(reader.error);
        reader.readAsDataURL(blob);
    });

    const encode = (canvas, type, quality) => new Promise((resolve) => canvas.toBlob(resolve, type, quality));

    // WebP when the browser can encode it, else JPEG; the quality steps down until the data URL fits
    const pack = async (canvas, limit, qualities) => {
        for (const q of qualities) {
            let blob = await encode(canvas, 'image/webp', q);
            if (!blob || blob.type !== 'image/webp') blob = await encode(canvas, 'image/jpeg', q);
            if (!blob) return null;
            const url = await toDataUrl(blob);
            if (url.length <= limit) return url;
        }
        return null;
    };

    const draw = async (ctx, layers, view, k, playerView, portraits) => {
        for (const layer of layers) {
            if (layer.svg) {
                const img = await svgImage(layer.el, view.x, view.y, view.w, view.h, Math.round(view.w * k), Math.round(view.h * k), playerView);
                if (img) ctx.drawImage(img, 0, 0, Math.round(view.w * k), Math.round(view.h * k));
                await yieldFrame();
                continue;
            }
            await token(ctx, layer.el, view, k, portraits);
        }
    };

    const token = async (ctx, el, view, k, portraits) => {
        const face = el.querySelector('.rf-vtt-token-face');
        if (!face) return;
        const board = el.closest('[data-board]');
        const zoom = parseFloat(board.dataset.zoom) || 1;
        const b = board.getBoundingClientRect();
        const r = face.getBoundingClientRect();
        // The face as it stands on the map (the page scales the board; the token may be mid-animation: its box is what is shown)
        const x = ((r.left - b.left) / zoom - view.x) * k, y = ((r.top - b.top) / zoom - view.y) * k;
        const w = r.width / zoom * k, h = r.height / zoom * k;
        if (x + w < 0 || y + h < 0 || x > view.w * k || y > view.h * k || w < 1) return;

        const style = getComputedStyle(face);
        const tokenStyle = getComputedStyle(el);
        const color = tokenStyle.getPropertyValue('--rf-token').trim() || '#ff7a1a';
        const isProp = el.classList.contains('prop');
        const down = el.classList.contains('fell-defeated') || el.classList.contains('fell-dying') || el.classList.contains('health-down');
        ctx.save();
        ctx.globalAlpha = down ? 0.55 : 1;
        const radius = isProp ? 8 * k : Math.min(w, h) / 2;
        // Ring, then face
        const ring = Math.max(2, 2 * k / zoom);
        roundRect(ctx, x - ring, y - ring, w + 2 * ring, h + 2 * ring, radius + ring);
        ctx.fillStyle = isProp ? (tokenStyle.getPropertyValue('--rf-prop').trim() || '#8b5e3c') : color;
        ctx.fill();
        roundRect(ctx, x, y, w, h, radius);
        ctx.fillStyle = isProp ? 'rgba(30,22,14,.95)' : color;
        ctx.fill();
        ctx.save();
        roundRect(ctx, x, y, w, h, radius);
        ctx.clip();
        const portrait = face.querySelector('img');
        const pic = portrait ? await portraitOf(portrait.currentSrc || portrait.src, portraits) : null;
        if (pic) {
            // object-fit: cover
            const s = Math.max(w / pic.naturalWidth, h / pic.naturalHeight);
            const dw = pic.naturalWidth * s, dh = pic.naturalHeight * s;
            ctx.drawImage(pic, x + (w - dw) / 2, y + (h - dh) / 2, dw, dh);
        } else if (face.querySelector('svg')) {
            const icon = face.querySelector('svg').cloneNode(true);
            icon.setAttribute('xmlns', 'http://www.w3.org/2000/svg');
            const tint = style.color || '#e7d3b5';
            icon.setAttribute('color', tint);
            icon.setAttribute('fill', tint);
            icon.setAttribute('width', 64);
            icon.setAttribute('height', 64);
            const img = await loadImage('data:image/svg+xml;charset=utf-8,' + encodeURIComponent(new XMLSerializer().serializeToString(icon)), false);
            if (img) ctx.drawImage(img, x + w * 0.225, y + h * 0.225, w * 0.55, h * 0.55);
        } else {
            const text = (face.textContent || '').trim();
            if (text) {
                ctx.fillStyle = '#0a0a0a';
                ctx.font = `900 ${Math.max(8, h * 0.4)}px system-ui, sans-serif`;
                ctx.textAlign = 'center';
                ctx.textBaseline = 'middle';
                ctx.fillText(text, x + w / 2, y + h / 2 + h * 0.03);
            }
        }
        ctx.restore();

        // The name under the token, as the page shows it (not for markers or tokens below others)
        const name = el.querySelector('.rf-vtt-token-name');
        if (name && name.textContent.trim()) {
            const font = Math.max(11, Math.round(Math.max(view.w, view.h) * k / 110));
            ctx.font = `700 ${font}px system-ui, sans-serif`;
            let text = name.textContent.trim();
            while (text.length > 3 && ctx.measureText(text).width > font * 14) text = text.slice(0, -2) + '…';
            const tw = ctx.measureText(text).width + font;
            const ty = y + h + ring + font * 0.35;
            ctx.fillStyle = 'rgba(10,10,10,.72)';
            roundRect(ctx, x + w / 2 - tw / 2, ty, tw, font * 1.5, font * 0.75);
            ctx.fill();
            ctx.fillStyle = '#ffffff';
            ctx.textAlign = 'center';
            ctx.textBaseline = 'middle';
            ctx.fillText(text, x + w / 2, ty + font * 0.78);
        }
        ctx.restore();
    };

    // Portraits of the page are read again with CORS, so the canvas stays clean; one that cannot be read leaves the initials
    const portraitOf = async (src, cache) => {
        if (!src) return null;
        if (!cache.has(src)) cache.set(src, loadImage(src, !src.startsWith('data:')));
        return cache.get(src);
    };

    // capture({ mode: 'view' | 'map', maxEdge, playerView }) — see the top of the file
    const capture = async (options) => {
        try {
            const opts = Object.assign({ mode: 'view', maxEdge: 1600, thumbEdge: 320, playerView: false }, options || {});
            const board = document.querySelector('[data-board]');
            const map = board && board.querySelector(':scope > img');
            if (!board || !map) return { error: 'no-map' };
            if (opts.playerView && board.querySelector('.rf-vtt-fog.master, .hidden-token')) return { error: 'master-view' };
            if (!map.complete || !map.naturalWidth) return { error: 'no-map' };

            const zoom = parseFloat(board.dataset.zoom) || 1;
            const W = parseFloat(board.style.width) || map.naturalWidth, H = parseFloat(board.style.height) || map.naturalHeight;
            let view = { x: 0, y: 0, w: W, h: H };
            const stage = board.closest('.rf-vtt-stage');
            if (opts.mode === 'view' && stage) {
                const s = stage.getBoundingClientRect(), b = board.getBoundingClientRect();
                const x = Math.max(0, (s.left - b.left) / zoom), y = Math.max(0, (s.top - b.top) / zoom);
                const w = Math.min(W - x, Math.min(s.right, b.right) / zoom - Math.max(s.left, b.left) / zoom);
                const h = Math.min(H - y, Math.min(s.bottom, b.bottom) / zoom - Math.max(s.top, b.top) / zoom);
                if (w > 16 && h > 16) view = { x, y, w, h };
            }
            const k = Math.min(1, opts.maxEdge / Math.max(view.w, view.h));
            const cw = Math.max(16, Math.round(view.w * k)), ch = Math.max(16, Math.round(view.h * k));
            const canvas = document.createElement('canvas');
            canvas.width = cw;
            canvas.height = ch;
            const ctx = canvas.getContext('2d');
            ctx.fillStyle = '#050505';
            ctx.fillRect(0, 0, cw, ch);

            // The map picture
            const sx = map.naturalWidth / W, sy = map.naturalHeight / H;
            ctx.imageSmoothingQuality = 'high';
            ctx.drawImage(map, view.x * sx, view.y * sy, view.w * sx, view.h * sy, 0, 0, cw, ch);
            await yieldFrame();

            // The layers in the page's stacking order
            const layers = [];
            let order = 0;
            for (const el of board.children) {
                const z = parseInt(getComputedStyle(el).zIndex, 10) || 0;
                if (el.tagName === 'svg' && (el.classList.contains('rf-vtt-grid') || el.classList.contains('rf-vtt-shapes') || el.classList.contains('rf-vtt-fog'))) {
                    layers.push({ el, svg: true, z, order: order++ });
                } else if (el.classList.contains('rf-vtt-token') && !el.classList.contains('hidden-token')) {
                    layers.push({ el, svg: false, z, order: order++ });
                }
            }
            layers.sort((a, b) => a.z - b.z || a.order - b.order);
            await draw(ctx, layers, view, cw / view.w, opts.playerView, new Map());

            const image = await pack(canvas, MAX_IMAGE, [0.82, 0.7, 0.55, 0.4]);
            if (!image) return { error: 'too-big' };
            const t = Math.min(1, opts.thumbEdge / Math.max(cw, ch));
            const thumbCanvas = document.createElement('canvas');
            thumbCanvas.width = Math.max(16, Math.round(cw * t));
            thumbCanvas.height = Math.max(16, Math.round(ch * t));
            const tctx = thumbCanvas.getContext('2d');
            tctx.imageSmoothingQuality = 'high';
            tctx.drawImage(canvas, 0, 0, thumbCanvas.width, thumbCanvas.height);
            const thumb = await pack(thumbCanvas, MAX_THUMB, [0.7, 0.5, 0.35]);
            if (!thumb) return { error: 'too-big' };
            return { image, thumb, width: cw, height: ch };
        } catch (e) {
            return { error: e && e.name === 'SecurityError' ? 'tainted' : 'failed' };
        }
    };

    // A short shutter flash over the table, so the capture is felt; gone by itself, and removed at once on request
    const flash = () => {
        const el = document.createElement('div');
        el.className = 'rf-snap-flash';
        el.setAttribute('aria-hidden', 'true');
        document.body.appendChild(el);
        setTimeout(() => el.remove(), 600);
    };

    return { capture, flash };
})();
