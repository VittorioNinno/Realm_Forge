// RealmForge Wrapped: the big number of a card counts up from zero as the card comes in (not with reduced motion); the
// card on show drawn as a 1080 px image (from what the page shows of it) to download or to copy for a chat.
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

    // ----- The card as an image: read from the stage, drawn on a canvas -----
    function read(stage) {
        const css = getComputedStyle(stage);
        const text = (sel, root = stage) => root.querySelector(sel)?.textContent.trim() ?? '';
        const bars = [...stage.querySelectorAll('.rf-wrapped-bars > span')];
        const big = stage.querySelector('[data-test=wrapped-big]');
        const meter = stage.querySelector('.rf-wrapped-meter');
        const labels = meter ? [...meter.querySelectorAll('.rf-wrapped-meter-labels span')] : [];
        const parts = meter ? [...meter.querySelectorAll('.rf-wrapped-meter-track > div')] : [];
        return {
            w1: css.getPropertyValue('--rf-w1').trim() || '#2b1055',
            w2: css.getPropertyValue('--rf-w2').trim() || '#ff8c00',
            total: bars.length,
            index: Math.max(0, bars.findIndex(b => b.classList.contains('now'))),
            icon: [...stage.querySelectorAll('.rf-wrapped-icon svg path')].map(p => p.getAttribute('d')),
            kicker: text('.rf-wrapped-kicker').toUpperCase(),
            big: big?.dataset.final ?? big?.textContent.trim() ?? '',
            line: text('.rf-wrapped-line'),
            meter: meter ? {
                left: labels[0]?.textContent.trim() ?? '', right: labels[1]?.textContent.trim() ?? '',
                leftColor: labels[0]?.style.color || '#34d399', rightColor: labels[1]?.style.color || '#f87171',
                leftPct: parseFloat(parts[0]?.style.width) || 0, sub: text('.rf-wrapped-meter-sub', meter)
            } : null,
            day: [...stage.querySelectorAll('.rf-wrapped-daycycle > div')].map(d => ({ name: text('strong', d), hours: text('span', d), on: d.classList.contains('on') })),
            grid: [...stage.querySelectorAll('.rf-wrapped-grid > div')].map(d => [text('span', d), text('strong', d)]),
            extra: [...stage.querySelectorAll('.rf-wrapped-extra li')].map(li => [text('span', li), text('strong', li)]),
            foot: [...stage.querySelectorAll('.rf-wrapped-foot span')].map(s => s.textContent.trim())
        };
    }

    function wrap(ctx, text, max) {
        const words = String(text).split(/\s+/), lines = [];
        let line = '';
        for (const w of words) {
            const t = line ? line + ' ' + w : w;
            if (ctx.measureText(t).width <= max || !line) line = t; else { lines.push(line); line = w; }
        }
        if (line) lines.push(line);
        return lines.flatMap(l => {
            if (ctx.measureText(l).width <= max) return [l];
            const out = []; let s = '';
            for (const ch of l) { if (ctx.measureText(s + ch).width > max && s) { out.push(s); s = ch; } else s += ch; }
            if (s) out.push(s);
            return out;
        });
    }

    function box(ctx, x, y, w, h, r) {
        ctx.beginPath(); ctx.moveTo(x + r, y);
        ctx.arcTo(x + w, y, x + w, y + h, r); ctx.arcTo(x + w, y + h, x, y + h, r);
        ctx.arcTo(x, y + h, x, y, r); ctx.arcTo(x, y, x + w, y, r); ctx.closePath();
    }

    // The stage is 384 px wide on the page: everything drawn at 1080 / 384
    async function draw(stage) {
        await document.fonts.ready;
        const c = read(stage);
        const W = 1080, H = 1680, s = W / 384;
        const cv = document.createElement('canvas'); cv.width = W; cv.height = H;
        const ctx = cv.getContext('2d');
        let g = ctx.createLinearGradient(0, 0, W * .55, H);
        g.addColorStop(0, c.w1); g.addColorStop(.82, '#090910'); g.addColorStop(1, '#090910');
        ctx.fillStyle = g; ctx.fillRect(0, 0, W, H);
        g = ctx.createRadialGradient(W * .18, H * .12, 0, W * .18, H * .12, Math.hypot(W, H) * .5);
        g.addColorStop(0, c.w2); g.addColorStop(1, 'rgba(0,0,0,0)');
        ctx.fillStyle = g; ctx.globalAlpha = .92; ctx.fillRect(0, 0, W, H);
        g = ctx.createRadialGradient(W * .86, H * .88, 0, W * .86, H * .88, Math.hypot(W, H) * .48);
        g.addColorStop(0, c.w2); g.addColorStop(1, 'rgba(0,0,0,0)');
        ctx.fillStyle = g; ctx.globalAlpha = .35; ctx.fillRect(0, 0, W, H);
        ctx.globalAlpha = 1;
        // The grid and the poster frame
        ctx.strokeStyle = 'rgba(255,255,255,.035)'; ctx.lineWidth = Math.max(1, s);
        for (let x = 32 * s; x < W; x += 32 * s) { ctx.beginPath(); ctx.moveTo(x, 0); ctx.lineTo(x, H); ctx.stroke(); }
        for (let y = 32 * s; y < H; y += 32 * s) { ctx.beginPath(); ctx.moveTo(0, y); ctx.lineTo(W, y); ctx.stroke(); }
        ctx.strokeStyle = 'rgba(255,255,255,.12)'; ctx.lineWidth = 1.2 * s;
        box(ctx, 12 * s, 12 * s, W - 24 * s, H - 24 * s, 12 * s); ctx.stroke();
        // The bars, all full up to the card on show
        const bw = (W - 40 * s - (c.total - 1) * 4 * s) / Math.max(1, c.total);
        for (let i = 0; i < c.total; i++) {
            ctx.fillStyle = i <= c.index ? '#fff' : 'rgba(255,255,255,.22)';
            box(ctx, 20 * s + i * (bw + 4 * s), 20 * s, bw, 3 * s, 1.5 * s); ctx.fill();
        }
        // The block measured, then centred
        const pad = 32 * s, maxW = W - pad * 2;
        let bigSize = (String(c.big).length > 11 ? 39 : 65) * s;
        ctx.font = `900 ${bigSize}px Cinzel, Georgia, serif`;
        let bigLines = wrap(ctx, c.big, maxW);
        while (bigLines.length > 3 && bigSize > 24 * s) { bigSize -= 2 * s; ctx.font = `900 ${bigSize}px Cinzel, Georgia, serif`; bigLines = wrap(ctx, c.big, maxW); }
        ctx.font = `400 ${15.2 * s}px Inter, system-ui, sans-serif`;
        const lineLines = c.line ? wrap(ctx, c.line, maxW) : [];
        const gap = 16 * s, icon = 48 * s, kickerH = 12 * s, bigLH = bigSize * 1.05, lineLH = 23 * s;
        const gridRows = Math.ceil(c.grid.length / 2);
        const extraH = c.meter ? (c.meter.sub ? 74 : 56) * s : c.day.length ? 44 * s : c.grid.length ? gridRows * 56 * s + (gridRows - 1) * 8 * s : c.extra.length ? c.extra.length * 36 * s + 8 * s : 0;
        let y = (H - (icon + gap + kickerH + gap + bigLines.length * bigLH + (lineLines.length ? gap + lineLines.length * lineLH : 0) + (extraH ? gap + extraH : 0))) / 2;
        ctx.fillStyle = 'rgba(0,0,0,.32)'; box(ctx, pad, y, icon, icon, 16 * s); ctx.fill();
        ctx.strokeStyle = 'rgba(255,255,255,.22)'; ctx.lineWidth = s; ctx.stroke();
        ctx.save(); ctx.translate(pad + 12 * s, y + 12 * s); ctx.scale(24 * s / 16, 24 * s / 16); ctx.fillStyle = c.w2;
        for (const d of c.icon) ctx.fill(new Path2D(d));
        ctx.restore();
        y += icon + gap;
        ctx.textBaseline = 'top'; ctx.fillStyle = 'rgba(255,255,255,.82)'; ctx.font = `800 ${12 * s}px Inter, system-ui, sans-serif`;
        if ('letterSpacing' in ctx) ctx.letterSpacing = `${2 * s}px`;
        ctx.fillText(c.kicker, pad, y);
        if ('letterSpacing' in ctx) ctx.letterSpacing = '0px';
        y += kickerH + gap;
        ctx.font = `900 ${bigSize}px Cinzel, Georgia, serif`; ctx.fillStyle = '#fff';
        ctx.shadowColor = 'rgba(0,0,0,.55)'; ctx.shadowBlur = 32 * s; ctx.shadowOffsetY = 8 * s;
        for (const l of bigLines) { ctx.fillText(l, pad, y); y += bigLH; }
        ctx.shadowColor = 'transparent'; ctx.shadowBlur = 0; ctx.shadowOffsetY = 0;
        if (lineLines.length) {
            y += gap * .8; ctx.font = `400 ${15.2 * s}px Inter, system-ui, sans-serif`; ctx.fillStyle = 'rgba(255,255,255,.9)';
            for (const l of lineLines) { ctx.fillText(l, pad, y); y += lineLH; }
        }
        if (extraH) y += gap;
        if (c.meter) {
            const m = c.meter;
            ctx.fillStyle = 'rgba(0,0,0,.34)'; box(ctx, pad, y, maxW, extraH, 12 * s); ctx.fill();
            ctx.strokeStyle = 'rgba(255,255,255,.1)'; ctx.lineWidth = s; ctx.stroke();
            ctx.font = `700 ${11.6 * s}px Inter, system-ui, sans-serif`;
            ctx.fillStyle = m.leftColor; ctx.textAlign = 'left'; ctx.fillText(m.left, pad + 16 * s, y + 12 * s);
            ctx.fillStyle = m.rightColor; ctx.textAlign = 'right'; ctx.fillText(m.right, pad + maxW - 16 * s, y + 12 * s);
            ctx.textAlign = 'left';
            const tx = pad + 16 * s, ty = y + 34 * s, tw = maxW - 32 * s, th = 8 * s, wl = tw * m.leftPct / 100;
            ctx.fillStyle = 'rgba(255,255,255,.12)'; box(ctx, tx, ty, tw, th, 4 * s); ctx.fill();
            if (wl > 0) { ctx.fillStyle = m.leftColor; box(ctx, tx, ty, wl, th, 4 * s); ctx.fill(); }
            if (tw - wl > 0) { ctx.fillStyle = m.rightColor; box(ctx, tx + wl, ty, tw - wl, th, 4 * s); ctx.fill(); }
            if (m.sub) {
                let size = 10.5 * s;
                ctx.font = `600 ${size}px Inter, system-ui, sans-serif`;
                while (ctx.measureText(m.sub).width > tw && size > 8 * s) { size -= .25 * s; ctx.font = `600 ${size}px Inter, system-ui, sans-serif`; }
                ctx.fillStyle = 'rgba(255,255,255,.66)'; ctx.fillText(m.sub, tx, y + 50 * s);
            }
        } else if (c.day.length) {
            const sw = (maxW - 24 * s) / 4;
            c.day.forEach((d, i) => {
                const sx = pad + i * (sw + 8 * s);
                ctx.fillStyle = d.on ? 'rgba(0,0,0,.48)' : 'rgba(0,0,0,.3)'; box(ctx, sx, y, sw, 44 * s, 8 * s); ctx.fill();
                ctx.strokeStyle = d.on ? c.w2 : 'rgba(255,255,255,.09)'; ctx.lineWidth = s; ctx.stroke();
                ctx.textAlign = 'center';
                ctx.font = `700 ${10.8 * s}px Inter, system-ui, sans-serif`; ctx.fillStyle = d.on ? '#fff' : 'rgba(255,255,255,.58)';
                ctx.fillText(d.name, sx + sw / 2, y + 9 * s);
                ctx.font = `700 ${9.6 * s}px Inter, system-ui, sans-serif`; ctx.fillStyle = d.on ? c.w2 : 'rgba(255,255,255,.4)';
                ctx.fillText(d.hours, sx + sw / 2, y + 25 * s);
            });
            ctx.textAlign = 'left';
        } else if (c.grid.length) {
            const cw = (maxW - 8 * s) / 2, ch = 56 * s;
            c.grid.forEach(([label, value], i) => {
                const cx = pad + (i % 2) * (cw + 8 * s), cy = y + Math.floor(i / 2) * (ch + 8 * s);
                ctx.fillStyle = 'rgba(0,0,0,.34)'; box(ctx, cx, cy, cw, ch, 8 * s); ctx.fill();
                ctx.strokeStyle = 'rgba(255,255,255,.1)'; ctx.lineWidth = s; ctx.stroke();
                ctx.fillStyle = '#fff'; ctx.font = `700 ${19 * s}px Cinzel, Georgia, serif`; ctx.fillText(value, cx + 12 * s, cy + 10 * s);
                ctx.fillStyle = 'rgba(255,255,255,.72)'; ctx.font = `600 ${11 * s}px Inter, system-ui, sans-serif`; ctx.fillText(label, cx + 12 * s, cy + 34 * s);
            });
        } else if (c.extra.length) {
            ctx.fillStyle = 'rgba(0,0,0,.34)'; box(ctx, pad, y, maxW, extraH, 12 * s); ctx.fill();
            ctx.strokeStyle = 'rgba(255,255,255,.1)'; ctx.lineWidth = s; ctx.stroke();
            let ry = y + 4 * s;
            c.extra.forEach(([label, value], i) => {
                ctx.font = `400 ${13.5 * s}px Inter, system-ui, sans-serif`; ctx.fillStyle = 'rgba(255,255,255,.78)'; ctx.textAlign = 'left';
                ctx.fillText(label, pad + 16 * s, ry + 11 * s);
                ctx.font = `800 ${13.5 * s}px Inter, system-ui, sans-serif`; ctx.fillStyle = '#fff'; ctx.textAlign = 'right';
                ctx.fillText(value, pad + maxW - 16 * s, ry + 11 * s);
                ctx.textAlign = 'left';
                if (i < c.extra.length - 1) {
                    ctx.strokeStyle = 'rgba(255,255,255,.08)';
                    ctx.beginPath(); ctx.moveTo(pad + 16 * s, ry + 36 * s); ctx.lineTo(pad + maxW - 16 * s, ry + 36 * s); ctx.stroke();
                }
                ry += 36 * s;
            });
        }
        // The foot: REALMFORGE and the year
        ctx.fillStyle = 'rgba(255,255,255,.68)'; ctx.font = `700 ${11 * s}px Cinzel, Georgia, serif`; ctx.textBaseline = 'alphabetic';
        if ('letterSpacing' in ctx) ctx.letterSpacing = `${2 * s}px`;
        ctx.textAlign = 'left'; ctx.fillText(c.foot[0] ?? 'REALMFORGE', 24 * s, H - 24 * s);
        ctx.textAlign = 'right'; ctx.fillText(c.foot[1] ?? '', W - 24 * s, H - 24 * s);
        return new Promise((resolve, reject) => cv.toBlob(b => b ? resolve(b) : reject(new Error('canvas')), 'image/png'));
    }

    // Saved as a file; true when the image was made
    async function save(selector, name) {
        const stage = document.querySelector(selector);
        if (!stage) return false;
        try {
            const blob = await draw(stage);
            const a = document.createElement('a');
            a.href = URL.createObjectURL(blob); a.download = name;
            document.body.appendChild(a); a.click(); a.remove();
            setTimeout(() => URL.revokeObjectURL(a.href), 4000);
            return true;
        } catch { return false; }
    }

    // Copied to the clipboard as an image (to paste in a chat); false where the browser does not allow it. The image is
    // given as a promise, so the copy is asked for while the click still counts (Safari wants it so)
    async function copy(selector) {
        const stage = document.querySelector(selector);
        if (!stage || !navigator.clipboard?.write || typeof ClipboardItem === 'undefined') return false;
        try {
            await navigator.clipboard.write([new ClipboardItem({ 'image/png': draw(stage) })]);
            return true;
        } catch { return false; }
    }

    return { countUp, save, copy };
})();
