// The weather over the table: a canvas laid over the map draws the rain, the snow, the fog, the wind, the sand or the
// heat of the day, only on the screen of whoever keeps it on (a choice of each browser) and never when the visual
// effects are off. It stops while the page is hidden and draws less with the reduced effects.
window.rfWeather = (() => {
    const key = 'rf-weather-fx';
    let canvas = null, ctx = null, host = null, kind = null, parts = [], frame = 0, last = 0, flash = 0, observer = null, w = 0, h = 0;

    function on() {
        try { return localStorage.getItem(key) !== 'off'; } catch { return true; }
    }

    function level() {
        return window.rfFx && window.rfFx.level ? window.rfFx.level() : 'full';
    }

    // How many particles a weather draws over the whole canvas (the reduced effects: a third)
    function count() {
        const area = Math.max(1, w * h / (1280 * 720));
        const base = { Rain: 220, HeavyRain: 420, Storm: 460, Snow: 160, Blizzard: 380, Wind: 70, Sandstorm: 320, Fog: 14, Cloudy: 6, Heatwave: 0 }[kind] || 0;
        return Math.round(base * area * (level() === 'reduced' ? 0.35 : 1));
    }

    function spawn(anywhere) {
        const p = { x: Math.random() * w, y: anywhere ? Math.random() * h : -20, z: 0.4 + Math.random() * 0.6 };
        if (kind === 'Fog' || kind === 'Cloudy') {
            p.r = (kind === 'Fog' ? 160 : 260) + Math.random() * 220;
            p.vx = (Math.random() * 0.4 + 0.1) * (Math.random() < 0.5 ? -1 : 1);
            p.y = Math.random() * h;
        } else if (kind === 'Wind' || kind === 'Sandstorm') {
            p.x = anywhere ? Math.random() * w : -40;
            p.y = Math.random() * h;
        }
        return p;
    }

    function resize() {
        if (!canvas || !host) return;
        const dpr = Math.min(2, window.devicePixelRatio || 1);
        w = host.clientWidth;
        h = host.clientHeight;
        canvas.width = Math.max(1, Math.round(w * dpr));
        canvas.height = Math.max(1, Math.round(h * dpr));
        ctx.setTransform(dpr, 0, 0, dpr, 0, 0);
        const n = count();
        while (parts.length < n) parts.push(spawn(true));
        parts.length = n;
    }

    function draw(t) {
        frame = requestAnimationFrame(draw);
        if (document.hidden || !ctx) return;
        const dt = Math.min(50, last ? t - last : 16) / 16;
        last = t;
        ctx.clearRect(0, 0, w, h);
        switch (kind) {
            case 'Rain': case 'HeavyRain': case 'Storm': rain(dt); break;
            case 'Snow': case 'Blizzard': snow(dt); break;
            case 'Fog': case 'Cloudy': fog(dt); break;
            case 'Wind': case 'Sandstorm': wind(dt); break;
            case 'Heatwave': heat(t); break;
        }
        if (kind === 'Storm' && level() === 'full') {
            if (flash <= 0 && Math.random() < 0.002 * dt) flash = 1;
            if (flash > 0) {
                ctx.fillStyle = `rgba(220, 230, 255, ${0.35 * flash})`;
                ctx.fillRect(0, 0, w, h);
                flash -= 0.06 * dt;
            }
        }
    }

    function rain(dt) {
        const heavy = kind !== 'Rain';
        ctx.fillStyle = heavy ? 'rgba(10, 20, 35, 0.18)' : 'rgba(10, 20, 35, 0.08)';
        ctx.fillRect(0, 0, w, h);
        ctx.strokeStyle = 'rgba(190, 210, 240, 0.45)';
        ctx.lineWidth = 1;
        ctx.beginPath();
        const slant = kind === 'Storm' ? 0.35 : 0.15;
        for (const p of parts) {
            const speed = (heavy ? 16 : 11) * p.z * dt;
            const len = (heavy ? 18 : 12) * p.z;
            ctx.moveTo(p.x, p.y);
            ctx.lineTo(p.x - len * slant, p.y + len);
            p.y += speed;
            p.x -= speed * slant;
            if (p.y > h + 20 || p.x < -20) Object.assign(p, spawn(false), { x: Math.random() * (w + 60) });
        }
        ctx.stroke();
    }

    function snow(dt) {
        const blizzard = kind === 'Blizzard';
        ctx.fillStyle = blizzard ? 'rgba(220, 230, 245, 0.16)' : 'rgba(220, 230, 245, 0.05)';
        ctx.fillRect(0, 0, w, h);
        ctx.fillStyle = 'rgba(255, 255, 255, 0.85)';
        for (const p of parts) {
            const r = (blizzard ? 1.6 : 2.2) * p.z;
            ctx.beginPath();
            ctx.arc(p.x, p.y, r, 0, Math.PI * 2);
            ctx.fill();
            p.y += (blizzard ? 3.2 : 1.1) * p.z * dt;
            p.x += (blizzard ? 4.5 * p.z : Math.sin(p.y / 40 + p.z * 10) * 0.6) * dt;
            if (p.y > h + 10 || p.x > w + 10) Object.assign(p, spawn(false), { x: Math.random() * w - (blizzard ? w * 0.3 : 0) });
        }
    }

    function fog(dt) {
        const fogged = kind === 'Fog';
        for (const p of parts) {
            const g = ctx.createRadialGradient(p.x, p.y, 0, p.x, p.y, p.r);
            g.addColorStop(0, fogged ? 'rgba(200, 205, 215, 0.32)' : 'rgba(0, 0, 0, 0.16)');
            g.addColorStop(1, 'rgba(200, 205, 215, 0)');
            ctx.fillStyle = g;
            ctx.fillRect(p.x - p.r, p.y - p.r, p.r * 2, p.r * 2);
            p.x += p.vx * dt;
            if (p.x < -p.r) p.x = w + p.r;
            if (p.x > w + p.r) p.x = -p.r;
        }
    }

    function wind(dt) {
        const sand = kind === 'Sandstorm';
        if (sand) {
            ctx.fillStyle = 'rgba(160, 110, 50, 0.28)';
            ctx.fillRect(0, 0, w, h);
        }
        ctx.strokeStyle = sand ? 'rgba(225, 180, 110, 0.55)' : 'rgba(230, 235, 245, 0.28)';
        ctx.lineWidth = sand ? 1.2 : 1;
        ctx.beginPath();
        for (const p of parts) {
            const len = (sand ? 10 : 60) * p.z;
            ctx.moveTo(p.x, p.y);
            ctx.lineTo(p.x + len, p.y + (sand ? 1 : 0));
            p.x += (sand ? 14 : 18) * p.z * dt;
            p.y += Math.sin(p.x / 90) * 0.4 * dt;
            if (p.x > w + 60) Object.assign(p, spawn(false));
        }
        ctx.stroke();
    }

    function heat(t) {
        const pulse = 0.08 + Math.sin(t / 900) * 0.03;
        const g = ctx.createLinearGradient(0, 0, 0, h);
        g.addColorStop(0, `rgba(255, 170, 60, ${pulse + 0.05})`);
        g.addColorStop(1, `rgba(255, 120, 30, ${pulse})`);
        ctx.fillStyle = g;
        ctx.fillRect(0, 0, w, h);
    }

    function stop() {
        cancelAnimationFrame(frame);
        frame = 0;
        if (observer) observer.disconnect();
        observer = null;
        canvas?.remove();
        canvas = ctx = host = null;
        parts = [];
        last = 0;
        flash = 0;
    }

    return {
        // Whether this browser keeps the weather over the table
        isOn: on,

        // Keeps (or takes away) the weather over the table in this browser
        setOn(value) {
            try { localStorage.setItem(key, value ? 'on' : 'off'); } catch { }
        },

        // Shows a weather over the element (the viewport of the table), or none: kind is the name of the weather
        show(el, weather) {
            const wanted = weather && on() && level() !== 'off' ? weather : null;
            if (!wanted || !el) { stop(); return; }
            if (host === el && kind === wanted && canvas) return;
            stop();
            host = el;
            kind = wanted;
            canvas = document.createElement('canvas');
            canvas.className = 'rf-weather-fx';
            canvas.setAttribute('aria-hidden', 'true');
            ctx = canvas.getContext('2d');
            el.appendChild(canvas);
            resize();
            if (window.ResizeObserver) {
                observer = new ResizeObserver(resize);
                observer.observe(el);
            }
            frame = requestAnimationFrame(draw);
        },

        stop
    };
})();
