// RealmForge 3D dice: real dice thrown across the screen (three.js and cannon-es physics, the dice-box-threejs
// library) that land on the faces the app already decided. The roll is never decided here: the dice only show it.
// The library is prepared while the page is idle, so the first roll does not wait for it; without WebGL, with
// reduced motion asked or switched off by the reader, the app keeps its flat animation.
//
// The look of the dice: resin, in a colour of the palette or any colour (RGB), for everyone; and special dice
// unlocked with a code (an easter egg, checked by the server), each with its own material and texture, a glow that
// breathes while they are on the screen and, on a natural 20 or 1 of the d20, an effect of its own.
window.rfDice3d = (() => {
    const key = 'rf-dice3d';
    const sides = new Set([4, 6, 8, 10, 12, 20, 100]);

    // The palette of resin: bright enough to read on the dark pages, numbers in a contrasting ink
    const colors = {
        forge: { background: '#ff8c00', foreground: '#141414', outline: '#7a4300' },
        ivory: { background: '#efe6d2', foreground: '#2a2117', outline: '#b9ab8c' },
        graphite: { background: '#4a4a52', foreground: '#ffb347', outline: '#1c1c20' },
        ruby: { background: '#c0262d', foreground: '#fff4dc', outline: '#4d0a0d' },
        emerald: { background: '#1f9d61', foreground: '#fff4dc', outline: '#0a3a23' },
        sapphire: { background: '#2f6fe0', foreground: '#fff4dc', outline: '#0d2659' },
        amethyst: { background: '#8e4fd6', foreground: '#fff4dc', outline: '#32125a' },
        teal: { background: '#13a3a8', foreground: '#06292a', outline: '#063d3f' }
    };
    // Earlier names of the palette, kept for the settings saved before
    const renamed = { obsidian: 'graphite' };

    // The special dice: their own colours, a texture painted here (no image files), a material, a glow that breathes
    // with the texture while they are on the screen (pulse) and, on a natural 1 or 20 of the d20, an effect of their own
    // (fx). Ember, stardust and dawn are shown locked until found; the others are secret: shown nowhere until unlocked
    const specials = {
        ember: { foreground: '#fff0b8', outline: '#3a0c00', background: '#5a1a08', material: 'metal', glow: '#ff6a10', glowIntensity: 0.85, pulse: 'lava', fx: { style: 'ember', colors: ['#ffe9a0', '#ff8a2a', '#ff4d00', '#ffd166'], dark: '#3a0c00' } },
        stardust: { foreground: '#ffffff', outline: '#1b0f4a', background: '#1d1a5a', material: 'glass', glow: '#8f7dff', glowIntensity: 0.55, pulse: 'twinkle', fx: { style: 'star', colors: ['#ffffff', '#fde68a', '#a5b4fc', '#f0abfc'], dark: '#1b0f4a' } },
        frost: { foreground: '#0b2a44', outline: '#e8f8ff', background: '#a8dcf5', material: 'glass', glow: '#9fe3ff', glowIntensity: 0.35, pulse: 'shimmer', fx: { style: 'shard', colors: ['#ffffff', '#c9f0ff', '#7fd3ff', '#e0fbff'], dark: '#1d4a66' } },
        storm: { foreground: '#e6f6ff', outline: '#04070c', background: '#1d2533', material: 'metal', glow: '#55d6ff', glowIntensity: 0.4, pulse: 'flicker', fx: { style: 'bolt', colors: ['#ffffff', '#9be7ff', '#55d6ff', '#c4b5fd'], dark: '#0b1220' } },
        bone: { foreground: '#173d1a', outline: '#c9ffd6', background: '#e6dcc3', material: 'none', glow: '#58ff8a', glowIntensity: 0.3, pulse: 'breath', fx: { style: 'wisp', colors: ['#e9dcff', '#a87bff', '#7b4fd6', '#e6dcc3'], dark: '#140a24' } },
        hoard: { foreground: '#3a2300', outline: '#fff2b0', background: '#c8961e', material: 'metal', glow: '#ffcf4a', glowIntensity: 0.45, pulse: 'glint', fx: { style: 'coin', colors: ['#fff2b0', '#ffd34d', '#e5a91a', '#ffffff'], dark: '#4a3000' } },
        abyss: { foreground: '#d7c2ff', outline: '#000000', background: '#0b0912', material: 'none', glow: '#7b3cff', glowIntensity: 0.6, pulse: 'throb', fx: { style: 'void', colors: ['#c4a1ff', '#7b3cff', '#4c1d95', '#f0e6ff'], dark: '#05030a' } },
        fey: { foreground: '#f6ffd9', outline: '#1d2a10', background: '#4a6b2c', material: 'wood', glow: '#c6ff6a', glowIntensity: 0.35, pulse: 'firefly', fx: { style: 'firefly', colors: ['#f7ff9e', '#c6ff6a', '#ffe5f4', '#a7f3d0'], dark: '#1d2a10' } },
        acid: { foreground: '#0d2b06', outline: '#d9ffcf', background: '#3fd14a', material: 'glass', glow: '#7dff3a', glowIntensity: 0.5, pulse: 'bubble', fx: { style: 'drop', colors: ['#d9ffcf', '#7dff3a', '#3fd14a', '#e8ff7a'], dark: '#12300a' } },
        arcane: { foreground: '#ffe9a8', outline: '#120a30', background: '#2a1a5e', material: 'glass', glow: '#b48bff', glowIntensity: 0.5, pulse: 'rune', fx: { style: 'rune', colors: ['#ffe9a8', '#ffd166', '#b48bff', '#ffffff'], dark: '#120a30' } },
        dawn: { foreground: '#5a3a00', outline: '#fffbe8', background: '#f3d27a', material: 'metal', glow: '#ffd76a', glowIntensity: 0.4, pulse: 'sunrise', fx: { style: 'sun', colors: ['#ffffff', '#fff1b8', '#ffd76a', '#ffb347'], dark: '#4a3000' } },
        blood: { foreground: '#ffe3e8', outline: '#1a0206', background: '#7a0a22', material: 'glass', glow: '#ff3b5c', glowIntensity: 0.4, pulse: 'heart', fx: { style: 'blood', colors: ['#ffd6dc', '#ff3b5c', '#9b0a2a', '#3a0410'], dark: '#1a0206' } },
        gear: { foreground: '#2a1a08', outline: '#fff1c7', background: '#c08a32', material: 'metal', glow: '#ffcf6a', glowIntensity: 0.3, pulse: 'shimmer', fx: { style: 'gear', colors: ['#fff1c7', '#e8b04a', '#b07a2a', '#6b4a1f'], dark: '#2a1a08' } },
        sands: { foreground: '#3a2a10', outline: '#fff4d6', background: '#d9b26b', material: 'none', glow: '#ffe2a0', glowIntensity: 0.3, pulse: 'breath', fx: { style: 'sands', colors: ['#fff4d6', '#e9c98a', '#c2964f', '#7a5a2e'], dark: '#2a1e0c' } },
        tide: { foreground: '#e6fbff', outline: '#031522', background: '#0e5a78', material: 'glass', glow: '#38d6ff', glowIntensity: 0.4, pulse: 'wave', fx: { style: 'wave', colors: ['#e6fbff', '#7fe3ff', '#1fb6e0', '#a7f3d0'], dark: '#031522' } }
    };

    let unlocked = new Set();
    let box = null, boxSound = null, look = null, layer = null, loading = null, hideTimer = null, fadeTimer = null, queue = Promise.resolve();
    const textures = {};

    function hexColor(value) {
        return /^#[0-9a-f]{6}$/i.test(value || '') ? value.toLowerCase() : null;
    }

    function read() {
        let s = {};
        try { s = JSON.parse(localStorage.getItem(key) || '{}') || {}; } catch { s = {}; }
        const color = renamed[s.color] || s.color;
        const skin = specials[s.skin] && unlocked.has(s.skin) ? s.skin : 'resin';
        return {
            enabled: s.enabled !== false,
            skin,
            color: colors[color] ? color : hexColor(color) || 'forge',
            sound: s.sound !== false,
            others: s.others !== false
        };
    }

    // The ink and outline that read on a colour chosen freely
    function inkFor(hex) {
        const n = parseInt(hex.slice(1), 16), r = n >> 16, g = (n >> 8) & 255, b = n & 255;
        const light = (0.299 * r + 0.587 * g + 0.114 * b) / 255 > 0.55;
        return { foreground: light ? '#141414' : '#fff4dc', outline: light ? '#3a3a3a' : '#000000' };
    }

    // A resin colour set: a colour of the palette, or of the reader, or of a player at the table
    function resin(color) {
        const preset = colors[color];
        if (preset) return { name: `rf-resin-${color}`, ...preset };
        const hex = hexColor(color) || colors.forge.background;
        return { name: `rf-resin-${hex.slice(1)}`, background: hex, ...inkFor(hex) };
    }

    // ----- Textures of the special dice, painted on a canvas -----

    const TEX = 256;

    function canvas(size) {
        const c = document.createElement('canvas');
        c.width = c.height = size;
        return c;
    }

    function rnd(seed) {
        let s = seed >>> 0;
        return () => (s = (s * 1664525 + 1013904223) >>> 0) / 4294967296;
    }

    // A ground of two or three colours across the face
    function ground(g, stops, radial) {
        const f = radial ? g.createRadialGradient(TEX / 2, TEX / 2, 20, TEX / 2, TEX / 2, TEX * 0.75) : g.createLinearGradient(0, 0, TEX, TEX);
        stops.forEach((c, i) => f.addColorStop(i / Math.max(1, stops.length - 1), c));
        g.fillStyle = f;
        g.fillRect(0, 0, TEX, TEX);
    }

    function speckle(g, r, count, color, size) {
        for (let i = 0; i < count; i++) {
            g.fillStyle = typeof color === 'function' ? color() : color;
            g.fillRect(r() * TEX, r() * TEX, size, size);
        }
    }

    // A wandering line (a crack, a vein, a bolt): its points
    function walk(r, steps, reach, start) {
        let [x, y] = start || [r() * TEX, r() * TEX];
        const path = [[x, y]];
        for (let s = 0; s < steps; s++) {
            x += (r() - 0.5) * reach;
            y += (r() - 0.5) * reach;
            path.push([x, y]);
        }
        return path;
    }

    function stroke(g, path, width, color, glow, blur) {
        g.save();
        g.strokeStyle = color;
        g.lineWidth = width;
        g.lineJoin = 'round';
        g.lineCap = 'round';
        if (glow) { g.shadowColor = glow; g.shadowBlur = blur || 8; }
        g.beginPath();
        path.forEach(([px, py], i) => i ? g.lineTo(px, py) : g.moveTo(px, py));
        g.stroke();
        g.restore();
    }

    // Ember: dark basalt split by glowing cracks of lava
    function emberTexture() {
        const c = canvas(TEX), g = c.getContext('2d'), r = rnd(7);
        ground(g, ['#7a2a0c', '#3a0e04'], true);
        speckle(g, r, 400, () => `rgba(0,0,0,${0.15 + r() * 0.25})`, 2);
        const bump = canvas(TEX), bg = bump.getContext('2d');
        bg.fillStyle = '#ffffff';
        bg.fillRect(0, 0, TEX, TEX);
        for (let k = 0; k < 9; k++) {
            const path = walk(r, 7, 70);
            stroke(g, path, 11, 'rgba(255,90,0,0.45)', '#ff5a00', 16);
            stroke(g, path, 4.5, '#ff8a2a', '#ff5a00', 8);
            stroke(g, path, 1.8, '#ffe9a0', '#ff5a00', 3);
            stroke(bg, path, 3, '#000000');
        }
        return { name: 'rf-ember', composite: 'source-over', texture: c, bump, material: 'metal' };
    }

    // Stardust: a night of deep blue and violet nebulae, scattered with stars
    function stardustTexture() {
        const c = canvas(TEX), g = c.getContext('2d'), r = rnd(11);
        ground(g, ['#1a2160', '#33208a', '#103e6e']);
        for (const [x, y, rad, color] of [[70, 80, 90, 'rgba(155,93,229,0.35)'], [190, 170, 100, 'rgba(0,187,249,0.22)'], [150, 60, 60, 'rgba(241,91,181,0.18)']]) {
            const n = g.createRadialGradient(x, y, 0, x, y, rad);
            n.addColorStop(0, color);
            n.addColorStop(1, 'rgba(0,0,0,0)');
            g.fillStyle = n;
            g.fillRect(0, 0, TEX, TEX);
        }
        for (let i = 0; i < 160; i++) {
            const x = r() * TEX, y = r() * TEX, big = r() > 0.93;
            g.fillStyle = r() > 0.8 ? '#fde68a' : '#ffffff';
            g.globalAlpha = 0.5 + r() * 0.5;
            g.beginPath();
            g.arc(x, y, big ? 1.6 : 0.4 + r() * 0.8, 0, Math.PI * 2);
            g.fill();
            if (big) {
                g.globalAlpha = 0.6;
                g.fillRect(x - 5, y - 0.4, 10, 0.8);
                g.fillRect(x - 0.4, y - 5, 0.8, 10);
            }
        }
        g.globalAlpha = 1;
        return { name: 'rf-stardust', composite: 'source-over', texture: c, material: 'glass' };
    }

    // Frost: pale ice with branching rime
    function frostTexture() {
        const c = canvas(TEX), g = c.getContext('2d'), r = rnd(23);
        ground(g, ['#e6f8ff', '#a8dcf5', '#6fb8e0']);
        const branch = (x, y, angle, length, depth) => {
            if (depth <= 0 || length < 4) return;
            const x2 = x + Math.cos(angle) * length, y2 = y + Math.sin(angle) * length;
            stroke(g, [[x, y], [x2, y2]], depth * 0.6, `rgba(255,255,255,${0.35 + depth * 0.1})`, '#ffffff', 4);
            branch(x2, y2, angle, length * 0.7, depth - 1);
            branch(x + Math.cos(angle) * length * 0.5, y + Math.sin(angle) * length * 0.5, angle + 1.05, length * 0.5, depth - 1);
            branch(x + Math.cos(angle) * length * 0.5, y + Math.sin(angle) * length * 0.5, angle - 1.05, length * 0.5, depth - 1);
        };
        for (let k = 0; k < 6; k++) branch(r() * TEX, r() * TEX, r() * Math.PI * 2, 36 + r() * 30, 4);
        speckle(g, r, 120, () => `rgba(255,255,255,${0.4 + r() * 0.6})`, 1.5);
        return { name: 'rf-frost', composite: 'source-over', texture: c, material: 'glass' };
    }

    // Storm: dark slate, forks of lightning
    function stormTexture() {
        const c = canvas(TEX), g = c.getContext('2d'), r = rnd(31);
        ground(g, ['#2b3547', '#1d2533', '#111722'], true);
        for (let i = 0; i < 6; i++) {
            const n = g.createRadialGradient(r() * TEX, r() * TEX, 0, r() * TEX, r() * TEX, 90);
            n.addColorStop(0, 'rgba(120,140,170,0.18)');
            n.addColorStop(1, 'rgba(0,0,0,0)');
            g.fillStyle = n;
            g.fillRect(0, 0, TEX, TEX);
        }
        for (let k = 0; k < 5; k++) {
            const path = walk(r, 8, 46);
            stroke(g, path, 6, 'rgba(85,214,255,0.35)', '#55d6ff', 14);
            stroke(g, path, 1.6, '#e6f6ff', '#9be7ff', 6);
            const fork = walk(r, 4, 30, path[3]);
            stroke(g, fork, 1, '#c9efff', '#55d6ff', 5);
        }
        return { name: 'rf-storm', composite: 'source-over', texture: c, material: 'metal' };
    }

    // Bone: old ivory, cracked, with faint green runes
    function boneTexture() {
        const c = canvas(TEX), g = c.getContext('2d'), r = rnd(41);
        ground(g, ['#f2ead6', '#e6dcc3', '#c9bc9a'], true);
        speckle(g, r, 300, () => `rgba(90,70,40,${0.05 + r() * 0.12})`, 2);
        for (let k = 0; k < 7; k++) stroke(g, walk(r, 5, 40), 1.2, 'rgba(70,55,30,0.55)');
        for (let k = 0; k < 10; k++) {
            const x = r() * TEX, y = r() * TEX, s = 6 + r() * 6;
            g.save();
            g.strokeStyle = 'rgba(40,200,90,0.8)';
            g.shadowColor = '#58ff8a';
            g.shadowBlur = 6;
            g.lineWidth = 1.4;
            g.beginPath();
            g.moveTo(x, y - s); g.lineTo(x, y + s);
            g.moveTo(x - s * 0.6, y - s * 0.3); g.lineTo(x + s * 0.6, y + s * 0.3);
            if (r() > 0.5) { g.moveTo(x - s * 0.5, y + s * 0.5); g.lineTo(x + s * 0.5, y + s * 0.5); }
            g.stroke();
            g.restore();
        }
        return { name: 'rf-bone', composite: 'source-over', texture: c, material: 'none' };
    }

    // Hoard: hammered gold, engraved with scales
    function hoardTexture() {
        const c = canvas(TEX), g = c.getContext('2d'), r = rnd(53);
        ground(g, ['#ffe08a', '#d9a426', '#9c6a10']);
        g.strokeStyle = 'rgba(110,70,0,0.35)';
        g.lineWidth = 1.2;
        for (let y = 0; y < TEX + 16; y += 14) {
            for (let x = (y / 14) % 2 ? 7 : 0; x < TEX + 16; x += 14) {
                g.beginPath();
                g.arc(x, y, 7, 0, Math.PI);
                g.stroke();
            }
        }
        speckle(g, r, 140, () => `rgba(255,250,220,${0.4 + r() * 0.6})`, 1.5);
        return { name: 'rf-hoard', composite: 'source-over', texture: c, material: 'metal' };
    }

    // Abyss: black, a violet whirl at the edges
    function abyssTexture() {
        const c = canvas(TEX), g = c.getContext('2d'), r = rnd(61);
        const f = g.createRadialGradient(TEX / 2, TEX / 2, 10, TEX / 2, TEX / 2, TEX * 0.72);
        f.addColorStop(0, '#000000');
        f.addColorStop(0.6, '#0b0912');
        f.addColorStop(1, '#3b1a7a');
        g.fillStyle = f;
        g.fillRect(0, 0, TEX, TEX);
        g.save();
        g.translate(TEX / 2, TEX / 2);
        for (let a = 0; a < 3; a++) {
            g.beginPath();
            for (let t = 0; t < 40; t += 0.2) {
                const rad = 4 + t * 3.2, ang = t * 0.55 + a * 2.09;
                const x = Math.cos(ang) * rad, y = Math.sin(ang) * rad;
                t ? g.lineTo(x, y) : g.moveTo(x, y);
            }
            g.strokeStyle = 'rgba(123,60,255,0.28)';
            g.lineWidth = 2;
            g.shadowColor = '#7b3cff';
            g.shadowBlur = 8;
            g.stroke();
        }
        g.restore();
        speckle(g, r, 50, () => `rgba(200,170,255,${0.2 + r() * 0.5})`, 1);
        return { name: 'rf-abyss', composite: 'source-over', texture: c, material: 'none' };
    }

    // Fey: living wood, moss and tiny lights
    function feyTexture() {
        const c = canvas(TEX), g = c.getContext('2d'), r = rnd(71);
        ground(g, ['#6b8a3a', '#4a6b2c', '#34501d']);
        for (let y = 0; y < TEX; y += 5) {
            g.beginPath();
            for (let x = 0; x <= TEX; x += 8) g.lineTo(x, y + Math.sin(x / 30 + y / 17) * 3);
            g.strokeStyle = `rgba(30,45,15,${0.15 + r() * 0.2})`;
            g.lineWidth = 1;
            g.stroke();
        }
        for (let i = 0; i < 9; i++) {
            const n = g.createRadialGradient(r() * TEX, r() * TEX, 0, r() * TEX, r() * TEX, 40);
            n.addColorStop(0, 'rgba(160,220,90,0.35)');
            n.addColorStop(1, 'rgba(0,0,0,0)');
            g.fillStyle = n;
            g.fillRect(0, 0, TEX, TEX);
        }
        for (let i = 0; i < 26; i++) {
            g.save();
            g.fillStyle = r() > 0.5 ? '#f7ff9e' : '#ffe5f4';
            g.shadowColor = '#f7ff9e';
            g.shadowBlur = 6;
            g.beginPath();
            g.arc(r() * TEX, r() * TEX, 1 + r() * 1.4, 0, Math.PI * 2);
            g.fill();
            g.restore();
        }
        return { name: 'rf-fey', composite: 'source-over', texture: c, material: 'wood' };
    }

    // Acid: green glass full of bubbles
    function acidTexture() {
        const c = canvas(TEX), g = c.getContext('2d'), r = rnd(83);
        ground(g, ['#8cff6a', '#3fd14a', '#1f8a24']);
        for (let i = 0; i < 45; i++) {
            const x = r() * TEX, y = r() * TEX, rad = 2 + r() * 9;
            g.beginPath();
            g.arc(x, y, rad, 0, Math.PI * 2);
            g.strokeStyle = 'rgba(230,255,210,0.55)';
            g.lineWidth = 1.2;
            g.stroke();
            g.beginPath();
            g.arc(x - rad * 0.35, y - rad * 0.35, rad * 0.25, 0, Math.PI * 2);
            g.fillStyle = 'rgba(255,255,255,0.6)';
            g.fill();
        }
        return { name: 'rf-acid', composite: 'source-over', texture: c, material: 'glass' };
    }

    // Arcane: indigo crystal, circles of golden runes
    function arcaneTexture() {
        const c = canvas(TEX), g = c.getContext('2d'), r = rnd(97);
        ground(g, ['#3b2680', '#2a1a5e', '#160d38'], true);
        for (let k = 0; k < 4; k++) {
            const x = r() * TEX, y = r() * TEX, rad = 24 + r() * 26;
            g.save();
            g.strokeStyle = 'rgba(255,209,102,0.7)';
            g.shadowColor = '#ffd166';
            g.shadowBlur = 6;
            g.lineWidth = 1.2;
            g.beginPath();
            g.arc(x, y, rad, 0, Math.PI * 2);
            g.arc(x, y, rad * 0.78, 0, Math.PI * 2);
            g.stroke();
            for (let i = 0; i < 8; i++) {
                const a = i / 8 * Math.PI * 2, gx = x + Math.cos(a) * rad * 0.89, gy = y + Math.sin(a) * rad * 0.89;
                g.beginPath();
                g.moveTo(gx - 2.5, gy - 2.5); g.lineTo(gx + 2.5, gy + 2.5);
                g.moveTo(gx + 2.5, gy - 2.5); g.lineTo(gx, gy);
                g.stroke();
            }
            g.beginPath();
            for (let i = 0; i <= 3; i++) {
                const a = i / 3 * Math.PI * 2 - Math.PI / 2;
                const px = x + Math.cos(a) * rad * 0.7, py = y + Math.sin(a) * rad * 0.7;
                i ? g.lineTo(px, py) : g.moveTo(px, py);
            }
            g.stroke();
            g.restore();
        }
        speckle(g, r, 60, () => `rgba(255,233,168,${0.3 + r() * 0.5})`, 1.2);
        return { name: 'rf-arcane', composite: 'source-over', texture: c, material: 'glass' };
    }

    // Dawn: pearl and gold, soft veins of light
    function dawnTexture() {
        const c = canvas(TEX), g = c.getContext('2d'), r = rnd(131);
        ground(g, ['#fff6dc', '#f3d27a', '#d9a441'], true);
        for (let k = 0; k < 7; k++) {
            const path = walk(r, 6, 60);
            stroke(g, path, 6, 'rgba(255,255,255,0.35)', '#fff1b8', 10);
            stroke(g, path, 1.6, 'rgba(200,138,30,0.55)');
        }
        speckle(g, r, 120, () => `rgba(255,255,255,${0.4 + r() * 0.5})`, 1.5);
        return { name: 'rf-dawn', composite: 'source-over', texture: c, material: 'metal' };
    }

    // Tide: deep water with the light of the surface playing on it, a little foam
    function tideTexture() {
        const c = canvas(TEX), g = c.getContext('2d'), r = rnd(173);
        ground(g, ['#1a7a9a', '#0e5a78', '#062a44'], true);
        for (let k = 0; k < 16; k++) {
            const path = walk(r, 5, 46);
            stroke(g, path, 1.4, 'rgba(127,227,255,0.45)', '#38d6ff', 6);
        }
        speckle(g, r, 140, () => `rgba(230,251,255,${0.2 + r() * 0.5})`, 1.4);
        return { name: 'rf-tide', composite: 'source-over', texture: c, material: 'glass' };
    }

    // Blood: dark crimson glass, darker veins through it and a few bright drops caught inside
    function bloodTexture() {
        const c = canvas(TEX), g = c.getContext('2d'), r = rnd(197);
        ground(g, ['#b0123a', '#7a0a22', '#2a0410'], true);
        for (let k = 0; k < 10; k++) stroke(g, walk(r, 6, 50), 2 + r() * 2, 'rgba(40,2,10,0.55)');
        for (let k = 0; k < 7; k++) stroke(g, walk(r, 4, 36), 1.2, 'rgba(255,90,120,0.4)', '#ff3b5c', 6);
        for (let i = 0; i < 26; i++) {
            const x = r() * TEX, y = r() * TEX, rad = 1.5 + r() * 3;
            g.fillStyle = `rgba(255,${60 + r() * 60},${90 + r() * 40},${0.35 + r() * 0.4})`;
            g.beginPath(); g.arc(x, y, rad, 0, Math.PI * 2); g.fill();
        }
        return { name: 'rf-blood', composite: 'source-over', texture: c, material: 'glass' };
    }

    // Gnomish gear: polished brass, rings of rivets and fine engraved teeth
    function gearTexture() {
        const c = canvas(TEX), g = c.getContext('2d'), r = rnd(211);
        ground(g, ['#f0c46a', '#c08a32', '#7a5218']);
        for (let k = 0; k < 5; k++) {
            const x = r() * TEX, y = r() * TEX, rad = 18 + r() * 30, n = 8 + Math.floor(r() * 6);
            g.strokeStyle = 'rgba(70,44,10,0.45)';
            g.lineWidth = 1.4;
            g.beginPath();
            for (let i = 0; i <= n * 4; i++) {
                const a = i / (n * 4) * Math.PI * 2, out = Math.floor(i / 2) % 2 ? 1 : 0.86;
                const px = x + Math.cos(a) * rad * out, py = y + Math.sin(a) * rad * out;
                i ? g.lineTo(px, py) : g.moveTo(px, py);
            }
            g.stroke();
            g.beginPath(); g.arc(x, y, rad * 0.3, 0, Math.PI * 2); g.stroke();
        }
        speckle(g, r, 90, () => `rgba(255,244,214,${0.35 + r() * 0.5})`, 1.5);
        return { name: 'rf-gear', composite: 'source-over', texture: c, material: 'metal' };
    }

    // Sands of time: golden sand blown in ripples, a few darker grains
    function sandsTexture() {
        const c = canvas(TEX), g = c.getContext('2d'), r = rnd(223);
        ground(g, ['#f0d49a', '#d9b26b', '#a8813f']);
        for (let y = 6; y < TEX; y += 9 + r() * 6) {
            g.strokeStyle = `rgba(122,90,46,${0.18 + r() * 0.2})`;
            g.lineWidth = 1.2;
            g.beginPath();
            for (let x = 0; x <= TEX; x += 8) { const py = y + Math.sin(x / 22 + y) * 3; x ? g.lineTo(x, py) : g.moveTo(x, py); }
            g.stroke();
        }
        speckle(g, r, 420, () => r() < 0.5 ? `rgba(255,248,224,${0.3 + r() * 0.5})` : `rgba(90,62,26,${0.25 + r() * 0.35})`, 1.2);
        return { name: 'rf-sands', composite: 'source-over', texture: c, material: 'none' };
    }

    const painters = { blood: bloodTexture, gear: gearTexture, sands: sandsTexture, dawn: dawnTexture, tide: tideTexture, ember: emberTexture, stardust: stardustTexture, frost: frostTexture, storm: stormTexture, bone: boneTexture, hoard: hoardTexture, abyss: abyssTexture, fey: feyTexture, acid: acidTexture, arcane: arcaneTexture };

    function textureOf(skin) {
        return textures[skin] ??= painters[skin]();
    }

    // ----- The texture breathing while the dice are on the screen: their glow follows a rhythm of their own -----

    const pulses = {
        lava: (t) => 0.75 + 0.25 * Math.sin(t * 2.2) + 0.08 * Math.sin(t * 7.3),
        twinkle: (t) => 0.85 + 0.2 * Math.sin(t * 9) * Math.sin(t * 3.1),
        shimmer: (t) => 0.8 + 0.25 * Math.sin(t * 1.6),
        flicker: (t, st) => {
            if (t > st.until && Math.random() < 0.025) { st.until = t + 0.08 + Math.random() * 0.1; st.peak = 1.8 + Math.random(); }
            return t < st.until ? st.peak : 0.6;
        },
        breath: (t) => 0.55 + 0.55 * (0.5 + 0.5 * Math.sin(t * 1.6)),
        glint: (t) => 0.8 + 1.4 * Math.pow(Math.max(0, Math.sin(t * 1.4)), 14),
        throb: (t) => 0.5 + 0.9 * Math.pow(0.5 + 0.5 * Math.sin(t * 1.1), 2),
        firefly: (t) => 0.75 + 0.3 * Math.sin(t * 2.7 + Math.sin(t * 1.3) * 2),
        bubble: (t) => 0.85 + 0.15 * Math.sin(t * 5) + 0.12 * Math.sin(t * 8.3 + 1),
        rune: (t) => 0.6 + 0.8 * Math.pow(Math.max(0, Math.sin(t * 2.4)), 4),
        sunrise: (t) => 0.8 + 0.3 * Math.sin(t * 1.2),
        wave: (t) => 0.75 + 0.25 * Math.sin(t * 2) + 0.1 * Math.sin(t * 3.7),
        // A heartbeat: two quick beats, then a rest
        heart: (t) => { const u = (t * 1.1) % 1; return 0.6 + 0.9 * Math.exp(-Math.pow((u - 0.1) / 0.04, 2)) + 0.6 * Math.exp(-Math.pow((u - 0.28) / 0.05, 2)); }
    };

    let pulseOn = false;

    function startPulse(b, special) {
        const f = pulses[special.pulse];
        if (!f || pulseOn) return;
        pulseOn = true;
        const st = { until: 0, peak: 1 };
        const step = (now) => {
            if (!pulseOn) return;
            const k = Math.max(0.1, f(now / 1000, st) + critFlare);
            for (const die of b.diceList || []) {
                const list = Array.isArray(die.material) ? die.material : [die.material];
                for (const m of list) if (m && m.emissive) m.emissiveIntensity = special.glowIntensity * k;
            }
            requestAnimationFrame(step);
        };
        requestAnimationFrame(step);
    }

    function stopPulse() {
        pulseOn = false;
    }

    // ----- The box -----

    function webgl() {
        try {
            const c = document.createElement('canvas');
            return !!(window.WebGLRenderingContext && (c.getContext('webgl2') || c.getContext('webgl')));
        } catch { return false; }
    }

    // Automated browsers keep the flat dice (the tests read the result at once), unless a test asks for them
    function automated() {
        let forced = false;
        try { forced = localStorage.getItem('rf-dice3d-test') === '1'; } catch { }
        return !!navigator.webdriver && !forced;
    }

    function reducedMotion() {
        return !!(window.matchMedia && window.matchMedia('(prefers-reduced-motion: reduce)').matches);
    }

    function available() {
        return !automated() && !reducedMotion() && webgl();
    }

    function ensureLayer() {
        if (layer && document.body.contains(layer)) return layer;
        layer = document.createElement('div');
        layer.id = 'rf-dice3d';
        layer.className = 'rf-dice3d-layer';
        layer.setAttribute('aria-hidden', 'true');
        document.body.appendChild(layer);
        return layer;
    }

    // ----- The throw: physics, faces, sounds, marks -----

    // Randomness of the motion only (where and how hard the dice fly): the faces shown are decided by the app
    const rand = () => {
        try { const a = new Uint32Array(1); crypto.getRandomValues(a); return a[0] / 4294967296; } catch { return Math.random(); }
    };

    // How each material behaves on the felt: bounce, grip, how long it keeps rolling, how heavy it feels. Resin rolls and
    // bounces, metal is heavy and stops sooner, glass is lively and slides, wood grips
    const materials = {
        resin: { desk: [0.55, 0.42], wall: 0.55, dice: [0.45, 0.45], damping: [0.14, 0.2], gravity: 800, power: 1, sound: 'plastic', shine: 60 },
        none: { desk: [0.55, 0.38], wall: 0.5, dice: [0.45, 0.4], damping: [0.15, 0.22], gravity: 800, power: 1, sound: 'plastic', shine: 25 },
        metal: { desk: [0.45, 0.26], wall: 0.4, dice: [0.35, 0.32], damping: [0.12, 0.26], gravity: 900, power: 1.1, sound: 'metal' },
        glass: { desk: [0.32, 0.5], wall: 0.6, dice: [0.3, 0.55], damping: [0.12, 0.16], gravity: 780, power: 0.95, sound: 'plastic' },
        wood: { desk: [0.7, 0.34], wall: 0.48, dice: [0.5, 0.38], damping: [0.16, 0.24], gravity: 820, power: 1, sound: 'wood' }
    };

    function physicsOf() {
        const special = look && specials[look.skin];
        return materials[special ? special.material : 'resin'] || materials.resin;
    }

    // The library adds three pairs, in this order: felt and dice, walls and dice, dice and dice
    function applyPhysics(b) {
        const m = physicsOf();
        const pairs = (b.world && b.world.contactmaterials) || [];
        if (pairs[0]) { pairs[0].friction = m.desk[0]; pairs[0].restitution = m.desk[1]; }
        if (pairs[1]) { pairs[1].restitution = m.wall; }
        if (pairs[2]) { pairs[2].friction = m.dice[0]; pairs[2].restitution = m.dice[1]; }
        if (b.world && b.world.gravity) b.world.gravity.set(0, 0, -9.8 * m.gravity);
    }

    // How far a die rests from flat: the smallest angle between a numbered face and the table (the face read is the one
    // upward, the bottom one for the d4). A die leaning on another or on the edge is thrown again
    function tiltOf(die) {
        try {
            const geo = die.geometry, normals = geo.getAttribute('normal').array, q = die.body.quaternion;
            const V = die.body.position.constructor;
            const up = die.shape === 'd4' ? -1 : 1;
            let best = Math.PI;
            for (let i = 0; i < geo.groups.length; i++) {
                if (geo.groups[i].materialIndex === 0) continue;
                const k = i * 9;
                const n = q.vmult(new V(normals[k], normals[k + 1], normals[k + 2]));
                const len = Math.hypot(n.x, n.y, n.z) || 1;
                best = Math.min(best, Math.acos(Math.max(-1, Math.min(1, n.z * up / len))));
            }
            return best;
        } catch { return 0; }
    }

    function tune(b) {
        // Each die: a little damping, still for a third of a second before it counts as resting (it rolls and bounces
        // instead of stopping dead)
        const spawn = b.spawnDice.bind(b);
        b.spawnDice = (vectors, reset) => {
            const die = spawn(vectors, reset);
            const target = die || reset || b.diceList[b.diceList.length - 1];
            if (target && target.body) {
                const m = physicsOf();
                target.body.sleepTimeLimit = 0.35;
                target.body.sleepSpeedLimit = 60;
                target.body.linearDamping = m.damping[0];
                target.body.angularDamping = m.damping[1];
            }
            return die;
        };

        // Thrown from any edge of the screen, toward the middle, never twice the same way: the direction is any angle,
        // the strength changes at every throw (and with the weight of the material)
        b.startClickThrow = function (text) {
            if (this.rolling) { this.clearDice(); this.rolling = false; }
            const w = this.display.currentWidth, h = this.display.currentHeight;
            const angle = rand() * Math.PI * 2, reach = 0.55 + rand() * 0.9;
            const dir = { x: Math.cos(angle) * w * reach || 1, y: Math.sin(angle) * h * reach || 1 };
            const dist = Math.hypot(dir.x, dir.y) + 100;
            const force = (2.5 + rand() * 1.4) * dist * this.strength * physicsOf().power;
            this.rfText = text;
            return this.getNotationVectors(text, dir, force, dist);
        };

        // The throw is played once out of sight to find where the dice rest, then shown: the faces are painted so that
        // the one on top is the value decided. A die resting on an edge (or still moving at the end) is thrown again,
        // from a new direction, at most three times
        b.rollDice = function (done) {
            if (this.notationVectors.error) { done.call(this); return; }
            const text = this.rfText;
            for (let attempt = 0; ; attempt++) {
                this.clearDice();
                for (const v of this.notationVectors.vectors) this.spawnDice(v);
                this.simulateThrow();
                const unfinished = this.iteration > this.iterationLimit;
                const cocked = this.diceList.some(d => d && tiltOf(d) > 0.3);
                if ((!unfinished && !cocked) || attempt >= 3 || !text) break;
                const again = this.startClickThrow(text);
                if (!again || again.error) break;
                this.notationVectors = again;
            }
            this.steps = 0;
            this.iteration = 0;
            for (let i = 0; i < this.diceList.length; ++i) {
                if (this.diceList[i]) this.spawnDice(this.notationVectors.vectors[i], this.diceList[i]);
            }
            const result = this.notationVectors.result || [];
            for (let i = 0; i < result.length; i++) {
                const die = this.diceList[i];
                if (die && die.getLastValue().value != result[i]) this.swapDiceFace(die, result[i]);
            }
            this.rolling = true;
            this.running = Date.now();
            this.last_time = 0;
            this.animateThrow(this.running, done);
        };

        // The sound of a hit follows how hard it was (the speed along the contact, not the speed of the die), with the
        // voice of the material and a slightly different pitch each time; a hard landing marks the felt
        b.eventCollide = function (event) {
            // The listener is on the die (target); body is what it hit: another die, or the felt and the walls (no mass)
            const self = event.target, other = event.body;
            if (!self || !other || this.animstate === 'simulate') return;
            let impact = 0;
            try { impact = Math.abs(event.contact.getImpactVelocityAlongNormal()); } catch { impact = self.velocity.length(); }
            const now = Date.now();
            const table = !(other.mass > 0);
            let felt = false;
            try { felt = table && Math.abs(event.contact.ni.z) > 0.7; } catch { }
            if (felt && impact > 900) {
                const die = (this.diceList || []).find(d => d && d.body === self);
                if (die) mark(this, die, impact);
            }
            if (!this.sounds || this.volume <= 0 || impact < 140) return;
            if (this.lastSoundStep === self.world.stepnumber || this.lastSound > now) return;
            const set = table
                ? (this.sounds_table[this.surface] || [])
                : (this.sounds_dice[physicsOf().sound] || this.sounds_dice[this.sound_dieMaterial] || []);
            let audio = set[Math.floor(rand() * set.length)];
            if (!audio) return;
            if (!audio.paused) audio = audio.cloneNode();
            audio.volume = Math.min(1, Math.pow(impact / 5000, 0.75)) * (this.volume / 100);
            try { audio.preservesPitch = false; audio.playbackRate = 0.9 + rand() * 0.2; } catch { }
            audio.play().catch(() => { });
            this.lastSoundStep = self.world.stepnumber;
            this.lastSound = now + 25;
        };

        // Softer, sharper shadows and a second, dimmer light from the other side for the reflections of the faces (set
        // again when the box is resized: the library makes its light anew)
        const size = b.setDimensions.bind(b);
        b.setDimensions = (dims) => {
            const r = size(dims);
            lights(b);
            return r;
        };
        lights(b);

        // The dice light up a little with their own colour, more when it is dark: every colour reads on the dark pages
        // (inside the scene: a CSS filter on the canvas can stop it being drawn under the particles). The special dice
        // glow with the colour of their texture; resin is glossy, metal satin, glass polished
        const factory = b.DiceFactory;
        const create = factory.createMaterials.bind(factory);
        factory.createMaterials = (...args) => {
            const materials = create(...args);
            const special = look && specials[look.skin];
            if (!special && look && look.background) {
                const n = parseInt(look.background.slice(1), 16);
                const luma = (0.299 * (n >> 16) + 0.587 * ((n >> 8) & 255) + 0.114 * (n & 255)) / 255;
                for (const m of materials) {
                    if (m && m.emissive) {
                        m.emissive.set(look.background);
                        m.emissiveIntensity = luma < 0.25 ? 0.55 : luma < 0.45 ? 0.3 : 0.12;
                    }
                    if (m && 'shininess' in m) m.shininess = physicsOf().shine;
                    if (m && m.specular && m.specular.setRGB) m.specular.setRGB(0.35, 0.35, 0.35);
                }
            }
            if (special) {
                for (const m of materials) {
                    if (m && m.emissive) {
                        m.emissive.set(special.glow);
                        m.emissiveIntensity = special.glowIntensity;
                        if (m.map) m.emissiveMap = m.map;
                    }
                    // Satin metal: without a reflected environment a true metal turns black
                    if (special.material === 'metal' && 'metalness' in m) { m.metalness = 0.3; m.roughness = 0.45; }
                    if (special.material === 'glass' && 'roughness' in m) { m.roughness = 0.05; m.metalness = 0.1; }
                    if (special.material === 'wood' && 'roughness' in m) { m.roughness = 0.8; m.metalness = 0; }
                    if (special.material === 'none' && 'shininess' in m) m.shininess = physicsOf().shine;
                }
            }
            return materials;
        };
    }

    let rim = null;
    function lights(b) {
        try {
            const light = b.light;
            if (!light) return;
            // Lighter on a slow device or with reduced effects: smaller shadows, no second light
            const lite = document.documentElement.classList.contains('rf-fx-reduced') || document.documentElement.classList.contains('rf-fx-off');
            light.shadow.mapSize.width = lite ? 1024 : 2048;
            light.shadow.mapSize.height = lite ? 1024 : 2048;
            light.shadow.bias = -0.0004;
            if (light.shadow.map) { light.shadow.map.dispose(); light.shadow.map = null; }
            const t = Math.max(b.display.containerWidth, b.display.containerHeight);
            if (rim) { b.scene.remove(rim); rim = null; }
            if (lite) return;
            rim = new light.constructor(0xfff4e0, (b.light_intensity || 1) * 0.35);
            rim.position.set(t / 2, -t / 2, t * 2.5);
            rim.target.position.set(0, 0, 0);
            rim.distance = t * 5;
            rim.angle = Math.PI / 4;
            rim.castShadow = false;
            b.scene.add(rim);
        } catch { }
    }

    // ----- Marks on the felt: a puff of dust where a die lands hard, and the ring of a natural 20 or 1 -----

    let marks = null, markList = [], markRun = false;

    function markLayer() {
        if (marks && layer && layer.contains(marks)) return marks;
        marks = document.createElement('canvas');
        marks.className = 'rf-dice3d-marks';
        layer.insertBefore(marks, layer.firstChild);
        return marks;
    }

    function mark(b, die, impact) {
        if (!layer) return;
        const { P, px } = space(b, die);
        const o = P(0, 0, 0);
        markList.push({ x: o.x, y: o.y, r: px * (0.9 + Math.min(1.2, impact / 4000)), born: performance.now(), life: 650, kind: 'dust' });
        drawMarks();
    }

    function ring(b, die, high) {
        if (!layer) return;
        const { P, px } = space(b, die);
        const o = P(0, 0, 0);
        const now = performance.now();
        for (let i = 0; i < 3; i++) markList.push({ x: o.x, y: o.y, r: px * 3.2, born: now + i * 220, life: 1300, kind: high ? 'high' : 'low' });
        drawMarks();
    }

    function drawMarks() {
        if (markRun) return;
        markRun = true;
        const c = markLayer(), g = c.getContext('2d');
        const frame = () => {
            const dpr = Math.min(2, window.devicePixelRatio || 1);
            if (c.width !== Math.round(innerWidth * dpr)) { c.width = Math.round(innerWidth * dpr); c.height = Math.round(innerHeight * dpr); }
            g.setTransform(dpr, 0, 0, dpr, 0, 0);
            g.clearRect(0, 0, innerWidth, innerHeight);
            const now = performance.now();
            markList = markList.filter(m => now - m.born < m.life);
            for (const m of markList) {
                const t = Math.max(0, (now - m.born) / m.life);
                if (now < m.born) continue;
                if (m.kind === 'dust') {
                    const r = m.r * (0.6 + ease(t) * 0.9);
                    const grad = g.createRadialGradient(m.x, m.y, r * 0.2, m.x, m.y, r);
                    grad.addColorStop(0, `rgba(0,0,0,${(0.22 * (1 - t)).toFixed(3)})`);
                    grad.addColorStop(0.7, `rgba(255,236,200,${(0.12 * (1 - t)).toFixed(3)})`);
                    grad.addColorStop(1, 'rgba(255,236,200,0)');
                    g.fillStyle = grad;
                    g.beginPath(); g.ellipse(m.x, m.y, r, r * 0.55, 0, 0, Math.PI * 2); g.fill();
                } else {
                    const color = m.kind === 'high' ? [255, 196, 64] : [220, 38, 38];
                    const r = m.r * (0.3 + ease(t) * 1.1);
                    g.save();
                    g.globalCompositeOperation = 'lighter';
                    g.strokeStyle = `rgba(${color[0]},${color[1]},${color[2]},${(0.75 * (1 - t)).toFixed(3)})`;
                    g.lineWidth = 4 * (1 - t) + 1;
                    g.shadowColor = `rgb(${color[0]},${color[1]},${color[2]})`;
                    g.shadowBlur = 18;
                    g.beginPath(); g.ellipse(m.x, m.y, r, r * 0.55, 0, 0, Math.PI * 2); g.stroke();
                    g.restore();
                }
            }
            if (markList.length > 0) requestAnimationFrame(frame);
            else { g.clearRect(0, 0, innerWidth, innerHeight); markRun = false; }
        };
        requestAnimationFrame(frame);
    }

    async function ensureBox(sound) {
        if (box && boxSound === sound && layer && layer.firstChild) return box;
        if (loading) await loading;
        if (box && boxSound === sound && layer && layer.firstChild) return box;
        loading = (async () => {
            const lib = await import(new URL('lib/dice3d/dice-box-threejs.es.js', document.baseURI).href);
            const DiceBox = lib.default;
            const host = ensureLayer();
            host.innerHTML = '';
            const next = new DiceBox('#rf-dice3d', {
                assetPath: new URL('lib/dice3d/', document.baseURI).href,
                sounds: sound,
                volume: 60,
                shadows: true,
                strength: 0.8,
                gravity_multiplier: 800,
                light_intensity: 1.1,
                theme_surface: 'green-felt',
                theme_customColorset: resin('forge')
            });
            await next.initialize();
            tune(next);
            box = next;
            boxSound = sound;
            look = { skin: 'resin', name: 'rf-resin-forge', background: colors.forge.background };
            applyPhysics(next);
        })();
        try { await loading; } finally { loading = null; }
        return box;
    }

    // The look of the next throw: a resin colour set, or a special die (its colours, texture and material set on the
    // library's dice factory, whose material cache is emptied so the dice are painted again)
    async function applyLook(b, skin, color) {
        const special = specials[skin];
        const set = special ? null : resin(color);
        const name = special ? `rf-${skin}` : set.name;
        if (look && look.name === name) return;
        if (special) {
            await b.updateConfig({ theme_customColorset: { name, background: special.background, foreground: special.foreground, outline: special.outline } });
            const f = b.DiceFactory;
            const tex = textureOf(skin);
            f.dice_texture = tex;
            f.dice_material = tex.material;
        } else {
            await b.updateConfig({ theme_customColorset: set });
        }
        look = { skin: special ? skin : 'resin', name, background: special ? special.background : set.background };
        b.DiceFactory.materials_cache = {};
        applyPhysics(b);
        await soundsOf(b);
    }

    // The voice of the material (metal and wood have their own hits), loaded the first time it is needed
    async function soundsOf(b) {
        const kind = physicsOf().sound;
        if (!b.sounds || !kind || (b.sounds_dice && b.sounds_dice[kind])) return;
        const count = { metal: 12, plastic: 15, wood: 12 }[kind] || 0;
        const list = [];
        for (let i = 1; i <= count; i++) {
            try { list.push(await b.loadAudio(`${b.assetPath}sounds/dicehit/dicehit_${kind}${i}.mp3`)); } catch { }
        }
        b.sounds_dice[kind] = list;
    }

    // "1d20+2d6@17,3,5": the dice grouped by kind, the faces in the same order (and the dice in that order, to find
    // the d20 of a critical on the screen). A d100 is thrown as at the table: the
    // tens die and a d10 for the units (73: 70 and 3; 100: 00 and 0)
    function notation(dice) {
        const groups = new Map();
        const thrown = [];
        for (const d of dice) {
            if (d.sides === 100) {
                const v = Math.min(100, Math.max(1, d.value));
                thrown.push({ sides: 100, value: v === 100 ? 100 : Math.floor(v / 10) * 10 || 100 });
                thrown.push({ sides: 10, value: v % 10 || 10 });
            } else {
                thrown.push(d);
            }
        }
        for (const d of thrown) {
            if (!groups.has(d.sides)) groups.set(d.sides, []);
            groups.get(d.sides).push(d);
        }
        const parts = [], values = [], ordered = [];
        for (const [n, faces] of groups) {
            parts.push(`${faces.length}d${n}`);
            values.push(...faces.map(f => f.value));
            ordered.push(...faces);
        }
        return { text: `${parts.join('+')}@${values.join(',')}`, thrown: ordered };
    }

    // ----- The critical moment: a natural 20 or 1 of the d20 of a special die -----
    //
    // Played in the space of the dice, not flat on the page: every point of the effect lives on the table or above it
    // (the box looks down on its table, z up) and is drawn through the camera of the dice, so the rings lie on the
    // table around the die, the light rises from the die towards the eye and the sparks grow as they come closer;
    // the die itself flares with the colour of the effect. A natural 20: the flare, rings across the table, a pillar of
    // light, the die's own burst (embers, stars, shards of ice, bolts, wisps, gold coins, a vortex, fireflies, drops of
    // acid, a magic circle drawn on the table), motes drifting up. A natural 1: the light dies: a shadow on the table,
    // cracks running out of the die, smoke rising, sparks falling back. About three seconds, on a canvas of its own.

    let fxCanvas = null;
    let critFlare = 0;
    let fxUnit = 34;
    let fxDie = false;

    function fxLayer() {
        if (fxCanvas && document.body.contains(fxCanvas)) return fxCanvas;
        fxCanvas = document.createElement('canvas');
        fxCanvas.className = 'rf-dice3d-fx';
        fxCanvas.setAttribute('aria-hidden', 'true');
        fxCanvas.dataset.test = 'dice3d-crit';
        document.body.appendChild(fxCanvas);
        return fxCanvas;
    }

    const TAU = Math.PI * 2;
    const ease = (t) => 1 - Math.pow(1 - Math.min(1, Math.max(0, t)), 3);
    const pick = (list) => list[Math.floor(Math.random() * list.length)];

    function rgba(hex, a) {
        const n = parseInt(hex.slice(1), 16);
        // Rounded: a tiny alpha in exponent form (1e-17) is not a colour, and a gradient stop would throw
        return `rgba(${n >> 16},${(n >> 8) & 255},${n & 255},${(Math.max(0, Math.min(1, a)) || 0).toFixed(3)})`;
    }

    // The space of the effect: world points (in die radii, z up from the table under the die) to the screen, with the
    // scale of a point at that height. Through the camera of the box when there is a die; else a view from above in
    // the middle of the screen (the preview of the settings)
    function space(b, die) {
        try {
            if (b && die && b.camera && die.position) {
                const V = die.position.constructor;
                const geo = die.geometry;
                if (geo && !geo.boundingSphere && geo.computeBoundingSphere) geo.computeBoundingSphere();
                const R = (geo && geo.boundingSphere ? geo.boundingSphere.radius : 40) * (die.scale ? die.scale.x : 1);
                const rect = layer.getBoundingClientRect();
                const cam = b.camera.position;
                const base = { x: die.position.x, y: die.position.y, z: die.position.z - R * 0.9 };
                const toScreen = (x, y, z) => {
                    const v = new V(base.x + x * R, base.y + y * R, base.z + z * R).project(b.camera);
                    const dist = Math.max(1, cam.z - (base.z + z * R));
                    return { x: rect.left + (v.x + 1) / 2 * rect.width, y: rect.top + (1 - v.y) / 2 * rect.height, k: (cam.z - base.z) / dist };
                };
                const o = toScreen(0, 0, 0), e = toScreen(1, 0, 0);
                const px = Math.max(8, Math.hypot(e.x - o.x, e.y - o.y));
                return { P: toScreen, px };
            }
        } catch { }
        const cx = innerWidth / 2, cy = innerHeight / 2, px = 34, eye = 14;
        return { P: (x, y, z) => { const k = eye / Math.max(1, eye - z); return { x: cx + x * px * k, y: cy - y * px * k, k }; }, px };
    }

    // A shape lying on the table (z = 0): its outline through the camera
    function onTable(P, points, z = 0) {
        return points.map(([x, y]) => P(x, y, z));
    }

    function circle(r, n = 56) {
        return Array.from({ length: n + 1 }, (_, i) => [Math.cos(i / n * TAU) * r, Math.sin(i / n * TAU) * r]);
    }

    function path(g, pts, close) {
        g.beginPath();
        pts.forEach((q, i) => i ? g.lineTo(q.x, q.y) : g.moveTo(q.x, q.y));
        if (close) g.closePath();
    }

    function glowLine(g, pts, width, color, glow) {
        g.save();
        g.strokeStyle = color;
        g.lineWidth = width;
        g.lineJoin = 'round';
        g.lineCap = 'round';
        g.shadowColor = glow || color;
        g.shadowBlur = glow ? 16 : 0;
        path(g, pts);
        g.stroke();
        g.restore();
    }

    // A jagged line on the table or in the air, in die radii
    function jagged3(from, to, roughness, steps = 8) {
        const out = [];
        for (let i = 0; i <= steps; i++) {
            const t = i / steps, off = i === 0 || i === steps ? 0 : (Math.random() - 0.5) * roughness;
            out.push([from[0] + (to[0] - from[0]) * t + off, from[1] + (to[1] - from[1]) * t + off * 0.7, from[2] + (to[2] - from[2]) * t]);
        }
        return out;
    }

    // A particle drawn at its place on the screen, its size following its height
    function drawParticle(g, q, p, style, life) {
        const a = p.alpha * (1 - life);
        if (a <= 0.01) return;
        const s = Math.max(0.5, p.size * q.k);
        g.save();
        g.translate(q.x, q.y);
        g.rotate(p.spin);
        g.globalAlpha = Math.min(1, a);
        g.fillStyle = p.color;
        g.strokeStyle = p.color;
        g.shadowColor = p.color;
        g.shadowBlur = 12;
        switch (style) {
            case 'star':
                g.beginPath();
                for (let i = 0; i < 8; i++) {
                    const r = i % 2 ? s * 0.35 : s * 1.4, ang = i / 8 * TAU;
                    g.lineTo(Math.cos(ang) * r, Math.sin(ang) * r);
                }
                g.closePath();
                g.fill();
                break;
            case 'shard':
                g.beginPath();
                g.moveTo(0, -s * 2); g.lineTo(s * 0.55, 0); g.lineTo(0, s * 2); g.lineTo(-s * 0.55, 0);
                g.closePath();
                g.fill();
                break;
            case 'coin': {
                const w = Math.abs(Math.cos(p.flip)) * s * 1.4 + 0.8;
                g.beginPath();
                g.ellipse(0, 0, w, s * 1.4, 0, 0, TAU);
                g.fill();
                g.globalAlpha = Math.min(1, a * 0.8);
                g.fillStyle = '#fffbe6';
                g.beginPath();
                g.ellipse(-w * 0.3, -s * 0.4, w * 0.25, s * 0.35, 0, 0, TAU);
                g.fill();
                break;
            }
            case 'drop':
                g.beginPath();
                g.moveTo(0, -s * 1.7);
                g.quadraticCurveTo(s, 0, 0, s);
                g.quadraticCurveTo(-s, 0, 0, -s * 1.7);
                g.fill();
                break;
            case 'wisp':
            case 'smoke': {
                const grad = g.createRadialGradient(0, 0, 0, 0, 0, s * 2.6);
                grad.addColorStop(0, rgba(p.color, 0.85));
                grad.addColorStop(1, rgba(p.color, 0));
                g.fillStyle = grad;
                g.shadowBlur = 0;
                g.beginPath();
                g.arc(0, 0, s * 2.6, 0, TAU);
                g.fill();
                break;
            }
            case 'ring':
                g.lineWidth = 1.2;
                g.shadowBlur = 4;
                g.beginPath();
                g.arc(0, 0, s, 0, TAU);
                g.stroke();
                break;
            default:
                g.beginPath();
                g.arc(0, 0, s, 0, TAU);
                g.fill();
        }
        g.restore();
    }

    const clamp01 = (t) => Math.min(1, Math.max(0, t));
    const lerp = (a, b, t) => a + (b - a) * t;
    // 0 before a, rising to 1 by b, 1 until c, falling to 0 by d
    const span = (t, a, b, c, d) => t < a ? 0 : t < b ? (t - a) / (b - a) : t < c ? 1 : t < d ? 1 - (t - c) / (d - c) : 0;
    const turn = (a) => ([x, y]) => [x * Math.cos(a) - y * Math.sin(a), x * Math.sin(a) + y * Math.cos(a)];
    const shift = (dx, dy) => ([x, y]) => [x + dx, y + dy];

    // A soft light (or shadow) lying on the table
    function pool(g, P, x, y, r, inner, outer, z = 0) {
        const o = P(x, y, z), e = P(x + r, y, z);
        const rr = Math.max(1, Math.hypot(e.x - o.x, e.y - o.y));
        const grad = g.createRadialGradient(o.x, o.y, 0, o.x, o.y, rr);
        grad.addColorStop(0, inner);
        grad.addColorStop(1, outer);
        g.fillStyle = grad;
        path(g, onTable(P, circle(r, 40).map(shift(x, y)), z), true);
        g.fill();
    }

    // A glowing blob at a point of the space, its size in die radii
    function blob(g, q, r, color, a) {
        const rr = Math.max(0.5, r * fxUnit * q.k);
        const grad = g.createRadialGradient(q.x, q.y, 0, q.x, q.y, rr);
        grad.addColorStop(0, rgba(color, a));
        grad.addColorStop(1, rgba(color, 0));
        g.fillStyle = grad;
        g.fillRect(q.x - rr, q.y - rr, rr * 2, rr * 2);
    }

    // Clears the effect drawn so far where the die stands, so what lies on the table passes under the die
    function hole(g, P) {
        if (!fxDie) return;
        const q = P(0, 0, 1.2), r = fxUnit * q.k * 1.05;
        g.save();
        g.globalCompositeOperation = 'destination-out';
        const grad = g.createRadialGradient(q.x, q.y, r * 0.6, q.x, q.y, r);
        grad.addColorStop(0, 'rgba(0,0,0,1)');
        grad.addColorStop(1, 'rgba(0,0,0,0)');
        g.fillStyle = grad;
        g.fillRect(q.x - r, q.y - r, r * 2, r * 2);
        g.restore();
    }

    function line3(g, P, pts, width, color, glow) {
        glowLine(g, pts.map(([x, y, z]) => P(x, y, z)), width, color, glow);
    }

    function particle(o) {
        return { x: 0, y: 0, z: 1, vx: 0, vy: 0, vz: 0, g: 0, drag: 1, size: 2, color: '#ffffff', alpha: 1, spin: Math.random() * TAU, vs: 0, flip: Math.random() * TAU, life: 1, born: 0, bounce: false, ...o };
    }

    function step(p, dt) {
        const d = Math.pow(p.drag, dt);
        p.vx *= d; p.vy *= d;
        p.vz += p.g * dt;
        p.x += p.vx * dt; p.y += p.vy * dt; p.z += p.vz * dt;
        if (p.z < 0) {
            p.z = 0;
            if (p.bounce && p.vz < -1.5) { p.vz = -p.vz * 0.35; p.vx *= 0.6; p.vy *= 0.6; }
            else { p.vz = 0; p.vx *= 0.85; p.vy *= 0.85; }
        }
        p.spin += p.vs * dt;
        p.flip += 9 * dt;
    }

    // Steps and draws a list of particles, dropping the spent ones
    function run(g, P, list, t, dt, style) {
        for (let i = list.length - 1; i >= 0; i--) {
            const p = list[i], life = (t - p.born) / p.life;
            if (life >= 1) { list.splice(i, 1); continue; }
            step(p, dt);
            drawParticle(g, P(p.x, p.y, p.z), p, p.style || style, life);
        }
    }

    // A small rune of strokes, in the plane, around (cx, cy)
    function glyph(seed, cx, cy, s) {
        const r = (n) => { const v = Math.sin(seed * 12.9898 + n * 78.233) * 43758.5453; return v - Math.floor(v); };
        const pts = [[cx, cy - s]];
        for (let i = 0; i < 3; i++) pts.push([cx + (r(i) - 0.5) * s * 2, cy + (r(i + 7) - 0.5) * s * 2]);
        pts.push([cx, cy + s]);
        return pts;
    }

    // A colour between two (#rrggbb), k from 0 to 1
    function mixHex(a, b, k) {
        const pa = parseInt(a.slice(1), 16), pb = parseInt(b.slice(1), 16);
        const ch = (sh) => Math.round(((pa >> sh) & 255) * (1 - k) + ((pb >> sh) & 255) * k);
        return '#' + ((1 << 24) | (ch(16) << 16) | (ch(8) << 8) | ch(0)).toString(16).slice(1);
    }

    // A soft round light of a colour, painted once and stamped many times: fire and mist are hundreds of them
    const sprites = {};
    function glowSprite(color) {
        if (sprites[color]) return sprites[color];
        const c = document.createElement('canvas');
        c.width = c.height = 64;
        const x = c.getContext('2d');
        const grad = x.createRadialGradient(32, 32, 0, 32, 32, 32);
        grad.addColorStop(0, rgba(color, 1));
        grad.addColorStop(0.35, rgba(color, 0.55));
        grad.addColorStop(1, rgba(color, 0));
        x.fillStyle = grad;
        x.fillRect(0, 0, 64, 64);
        return (sprites[color] = c);
    }

    function stamp(g, q, r, color, a) {
        if (a <= 0.005 || r < 0.5) return;
        g.globalAlpha = Math.min(1, a);
        g.drawImage(glowSprite(color), q.x - r, q.y - r, r * 2, r * 2);
        g.globalAlpha = 1;
    }

    // A tongue of fire standing at q (on the screen), h high and w wide in pixels, its tip leaning by wob
    function tongue(g, q, h, w, wob, a, fx) {
        if (h < 1 || a <= 0.01) return;
        g.save();
        g.translate(q.x, q.y);
        g.globalAlpha = Math.min(1, a);
        const grad = g.createLinearGradient(0, 0, 0, -h);
        grad.addColorStop(0, rgba(fx.colors[0], 0.95));
        grad.addColorStop(0.3, rgba(fx.colors[3], 0.9));
        grad.addColorStop(0.65, rgba(fx.colors[1], 0.75));
        grad.addColorStop(1, rgba(fx.colors[2], 0));
        g.fillStyle = grad;
        g.beginPath();
        g.moveTo(-w / 2, 0);
        g.bezierCurveTo(-w / 2, -h * 0.45, wob * w - w * 0.2, -h * 0.65, wob * w, -h);
        g.bezierCurveTo(wob * w + w * 0.2, -h * 0.65, w / 2, -h * 0.45, w / 2, 0);
        g.quadraticCurveTo(0, w * 0.3, -w / 2, 0);
        g.fill();
        g.restore();
    }

    // A star of four long rays and a soft halo, at a point of the screen
    function sparkle(g, x, y, s, color, a) {
        if (a <= 0.01 || s <= 0) return;
        g.save();
        g.translate(x, y);
        g.globalAlpha = Math.min(1, a);
        const grad = g.createRadialGradient(0, 0, 0, 0, 0, s * 2.4);
        grad.addColorStop(0, rgba(color, 0.6));
        grad.addColorStop(1, rgba(color, 0));
        g.fillStyle = grad;
        g.fillRect(-s * 2.4, -s * 2.4, s * 4.8, s * 4.8);
        g.fillStyle = '#ffffff';
        g.beginPath();
        g.moveTo(0, -s * 2); g.lineTo(s * 0.2, -s * 0.2); g.lineTo(s * 2, 0); g.lineTo(s * 0.2, s * 0.2);
        g.lineTo(0, s * 2); g.lineTo(-s * 0.2, s * 0.2); g.lineTo(-s * 2, 0); g.lineTo(-s * 0.2, -s * 0.2);
        g.closePath();
        g.fill();
        g.restore();
    }

    // A bolt on the screen from a to b: each segment split, its middle pushed aside, the push halving at each level;
    // a few branches leave it. Lines of points; a branch is marked
    function bolt2(a, b, spread, depth, branches) {
        let pts = [a, b];
        for (let d = 0; d < depth; d++) {
            const next = [pts[0]];
            for (let i = 1; i < pts.length; i++) {
                const p = pts[i - 1], q = pts[i], len = Math.hypot(q.x - p.x, q.y - p.y) || 1;
                const off = (Math.random() - 0.5) * spread * len;
                next.push({ x: (p.x + q.x) / 2 - (q.y - p.y) / len * off, y: (p.y + q.y) / 2 + (q.x - p.x) / len * off }, q);
            }
            pts = next;
        }
        const out = [pts];
        for (let i = 0; i < branches; i++) {
            const from = pts[Math.floor(pts.length * (0.2 + Math.random() * 0.55))];
            const ang = Math.atan2(b.y - a.y, b.x - a.x) + (Math.random() > 0.5 ? 1 : -1) * (0.35 + Math.random() * 0.5);
            const len = Math.hypot(b.x - a.x, b.y - a.y) * (0.15 + Math.random() * 0.25);
            const branch = bolt2(from, { x: from.x + Math.cos(ang) * len, y: from.y + Math.sin(ang) * len }, spread, Math.max(2, depth - 2), 0)[0];
            branch.branch = true;
            out.push(branch);
        }
        return out;
    }

    // A bolt drawn as light: a wide faint aura, a coloured glow, a white core
    function drawBolt(g, lines, fx, a) {
        if (a <= 0.01) return;
        for (const [w, color, blur] of [[10, rgba(fx.colors[2], 0.16 * a), 0], [4, rgba(fx.colors[1], 0.55 * a), 14], [1.6, rgba('#ffffff', 0.95 * a), 6]]) {
            g.save();
            g.strokeStyle = color;
            g.lineJoin = 'round';
            g.lineCap = 'round';
            g.shadowColor = fx.colors[2];
            g.shadowBlur = blur;
            for (const l of lines) {
                g.lineWidth = l.branch ? w * 0.5 : w;
                path(g, l);
                g.stroke();
            }
            g.restore();
        }
    }

    // ----- One effect for each die: (ctx) => a frame (t, dt) drawn in the space of the die -----
    // ctx: g (the canvas), P (world → screen), fx (the colours), high (a natural 20, else a natural 1)

    const effects = {
        // The dragon's fire: a fireball bursts out of the die, flames flying out on every side and a shock of heat
        // running over the table; then the fire catches and spreads across the table in a ring that runs outward,
        // leaving it scorched and smoking. Each flame is a disc with a faint halo three times wider, cooling from yellow
        // to red (as in Canvas Flames). A 1: only a burst of sparks and a puff of grey smoke
        ember({ g, P, fx, high }) {
            const flames = [], embers = [], smoke = [], scorch = [];
            // The burn, worked out like a sheet of paper catching fire: a field of noise (several octaves) bends the
            // front, so the wood chars in ragged tongues; just ahead of it the table browns, on it the fire glows, and
            // behind it the wood is black. It is drawn into a small picture laid flat on the table
            const N = 150, EXT = 5.6;
            const hashN = (x, y) => { const v = Math.sin(x * 127.1 + y * 311.7) * 43758.5453; return v - Math.floor(v); };
            const vnoise = (x, y) => { const ix = Math.floor(x), iy = Math.floor(y), fx2 = x - ix, fy = y - iy, ux = fx2 * fx2 * (3 - 2 * fx2), uy = fy * fy * (3 - 2 * fy); return lerp(lerp(hashN(ix, iy), hashN(ix + 1, iy), ux), lerp(hashN(ix, iy + 1), hashN(ix + 1, iy + 1), ux), uy); };
            const fbm = (x, y) => { let s = 0, a = 0.5, m = 0; for (let i = 0; i < 4; i++) { s += a * vnoise(x, y); m += a; a *= 0.55; x *= 2; y *= 2; } return s / m; };
            const seed = Math.random() * 50;
            const level = new Float32Array(N * N), grain = new Float32Array(N * N);
            if (high) for (let j = 0; j < N; j++) for (let i = 0; i < N; i++) {
                const x = (i / (N - 1) * 2 - 1) * EXT, y = (j / (N - 1) * 2 - 1) * EXT;
                level[j * N + i] = Math.hypot(x, y) / 4.9 + (fbm(x * 0.55 + seed, y * 0.55) - 0.5) * 0.55;
                grain[j * N + i] = fbm(x * 2.2 + seed, y * 2.2 + 7);
            }
            const levelAt = (x, y) => { const i = Math.round((x / EXT + 1) / 2 * (N - 1)), j = Math.round((y / EXT + 1) / 2 * (N - 1)); return i < 0 || j < 0 || i >= N || j >= N ? 9 : level[j * N + i]; };
            let sheet = null, sheetG = null, img = null, gsheet = null, gsheetG = null, gimg = null;
            // A smaller picture of the heat alone, laid over it in light and smoothed out: the glow of the burning edge
            const GN = N / 3, glowSum = new Float32Array(GN * GN);
            const drawBurn = (prog, t, out) => {
                if (!sheet) { sheet = document.createElement('canvas'); sheet.width = sheet.height = N; sheetG = sheet.getContext('2d'); img = sheetG.createImageData(N, N); }
                const d = img.data, edge = 0.06;
                glowSum.fill(0);
                for (let k = 0; k < N * N; k++) {
                    const L = level[k], gr = grain[k];
                    let r = 0, gg = 0, b = 0, a = 0;
                    if (L < prog - edge) {
                        // Charred: black, a little brown in the grain
                        const deep = clamp01((prog - edge - L) / 0.25);
                        r = 22 + gr * 26 * (1 - deep); gg = 10 + gr * 10 * (1 - deep); b = 4; a = (0.62 + 0.25 * deep) * out;
                    } else if (L < prog) {
                        // The burning edge: dark under the fire, glowing on top of it, flickering with the grain
                        const u = (L - (prog - edge)) / edge, fl = 0.6 + 0.4 * Math.sin(t * 9 + gr * 20);
                        const heat = Math.sin(Math.PI * u) * fl;
                        r = 60 + 195 * heat; gg = 18 + 150 * heat * heat; b = 4 + 60 * heat * heat * heat; a = out * (0.65 + 0.35 * heat);
                        // and the same heat, softer, into the glow picture
                        const gi = ((k / N | 0) / 3 | 0) * GN + ((k % N) / 3 | 0);
                        glowSum[gi] = Math.max(glowSum[gi], heat);
                    } else if (L < prog + 0.07) {
                        // Just ahead of the fire the wood browns
                        const u = (L - prog) / 0.07;
                        r = 70; gg = 34; b = 10; a = 0.45 * (1 - u) * (1 - u) * out;
                    }
                    d[k * 4] = r; d[k * 4 + 1] = gg; d[k * 4 + 2] = b; d[k * 4 + 3] = a * 255;
                }
                sheetG.putImageData(img, 0, 0);
                if (!gsheet) { gsheet = document.createElement('canvas'); gsheet.width = gsheet.height = GN; gsheetG = gsheet.getContext('2d'); gimg = gsheetG.createImageData(GN, GN); }
                const gd = gimg.data;
                for (let k = 0; k < GN * GN; k++) { const h = glowSum[k]; gd[k * 4] = 255; gd[k * 4 + 1] = 110 + 90 * h; gd[k * 4 + 2] = 20 + 40 * h; gd[k * 4 + 3] = 255 * Math.min(1, h * 0.9) * out; }
                gsheetG.putImageData(gimg, 0, 0);
                const A = P(-EXT, -EXT, 0), B = P(EXT, -EXT, 0), C = P(-EXT, EXT, 0);
                g.save();
                g.globalCompositeOperation = 'source-over';
                g.transform((B.x - A.x) / N, (B.y - A.y) / N, (C.x - A.x) / N, (C.y - A.y) / N, A.x, A.y);
                g.imageSmoothingEnabled = true;
                g.drawImage(sheet, 0, 0);
                // The glow: the heat picture stretched over the same square, a little wider each way, in light
                g.globalCompositeOperation = 'lighter';
                g.globalAlpha = 0.55;
                g.drawImage(gsheet, -N * 0.01, -N * 0.01, N * 1.02, N * 1.02);
                g.globalAlpha = 0.3;
                g.drawImage(gsheet, -N * 0.03, -N * 0.03, N * 1.06, N * 1.06);
                g.restore();
            };
            // Specks that go on smouldering in the burnt wood once the fire has passed
            const glow = Array.from({ length: 90 }, () => { const a = Math.random() * TAU, d = 1.2 + Math.sqrt(Math.random()) * 3.4; return { x: Math.cos(a) * d, y: Math.sin(a) * d, d, r: 0.06 + Math.random() * 0.12, ph: Math.random() * TAU, f: 3 + Math.random() * 5 }; });
            let burst = false;
            const heat = ['#ffe9a8', '#ffc23d', '#ff8a1e', '#f0560f', '#c0300a', '#7a1a06'];
            // A flame: a soft light that grows as it cools, drawn longer along the way it moves (a lick, not a ball)
            const disc = (f, age) => {
                // A spark of the fire: it shrinks as it rises and cools, so the many of them taper into flames
                const q = P(f.x, f.y, f.z);
                const r = f.r * Math.pow(1 - age, 0.8) * fxUnit * q.k;
                if (r < 0.4) return;
                const a = (age < 0.08 ? age / 0.08 : 1) * f.ta;
                g.globalAlpha = Math.min(1, a * (f.core ? 0.5 : 0.34));
                g.drawImage(glowSprite(heat[Math.min(heat.length - 1, Math.floor(age * heat.length))]), q.x - r, q.y - r * 1.4, r * 2, r * 2.8);
                g.globalAlpha = 1;
            };
            return (t, dt) => {
                if (high) {
                    const front = 1.3 + ease(clamp01((t - 0.15) / 1.5)) * 3.6;
                    const burning = t > 0.2 && t < 1.75;
                    // The table scorched where the fire passed
                    const burn = t > 0.15 ? 1 : 0;
                    if (burn > 0) {
                        // The table burnt where the fire passed, drawn from the burn map
                        const ch = 1 - clamp01((t - 2.45) / 0.5);
                        drawBurn(front / 4.9, t, ch);
                        g.globalCompositeOperation = 'lighter';
                        for (const e of glow) {
                            if (levelAt(e.x, e.y) > front / 4.9 - 0.06) continue;
                            const passed = clamp01((front - e.d) / 1.2), out = 1 - clamp01((t - 1.6 - e.d * 0.12) / 0.9);
                            const k = passed * out * (0.55 + 0.45 * Math.sin(t * e.f + e.ph));
                            if (k <= 0.02) continue;
                            const q = P(e.x, e.y, 0);
                            stamp(g, q, e.r * 3 * fxUnit * q.k, '#ff5a0a', 0.35 * k);
                            stamp(g, q, e.r * fxUnit * q.k, '#ffc23d', 0.8 * k);
                        }
                    }
                    g.globalCompositeOperation = 'screen';
                    pool(g, P, 0, 0, front + 1.5, `rgba(255,110,20,${(0.1 * span(t, 0.2, 0.5, 1.6, 2.4)).toFixed(3)})`, 'rgba(255,60,0,0)');
                    // The shock of heat
                    const sw = clamp01((t - 0.04) / 0.45);
                    if (sw > 0 && sw < 1) line3(g, P, circle(1 + ease(sw) * 5, 64).map(([x, y]) => [x, y, 0.05]), 3 * (1 - sw) + 0.8, `rgba(255,170,80,${(0.22 * (1 - sw)).toFixed(3)})`);
                    // The fireball: flames thrown out on every side, a white-hot heart among them
                    if (!burst && t > 0.03) {
                        burst = true;
                        for (let i = 0; i < 110; i++) {
                            const a = Math.random() * TAU, el = Math.random(), sp = 4 + Math.random() * 7;
                            flames.push({ x: Math.cos(a) * 0.6, y: Math.sin(a) * 0.6, z: 1 + Math.random() * 0.4, vx: Math.cos(a) * sp * (1 - el * 0.5), vy: Math.sin(a) * sp * (1 - el * 0.5), vz: el * 5, born: t, life: 0.35 + Math.random() * 0.35, r: 0.6 + Math.random() * 0.5, h: Math.random() * 10 - 5, ta: 0.3, core: false, drag: 0.12, lift: 7 });
                        }
                    }
                    // The fire catching on the table: along a front that runs outward, sparks of fire are fed in all the time
                    // and rise, shrinking; together they burn as a ring of real flames, lower behind the front
                    const blaze = span(t, 0.15, 0.45, 1.55, 2.3);
                    if (blaze > 0) {
                        g.globalCompositeOperation = 'lighter';
                        // A few sparks thrown up off the burning edge
                        const n = Math.random() < 0.8 * Math.min(4, dt * 60) * blaze ? 3 : 0;
                        for (let i = 0; i < n; i++) {
                            const a = Math.random() * TAU, ca = Math.cos(a), sa = Math.sin(a);
                            let lo = 0.3, hi = EXT - 0.1;
                            for (let it = 0; it < 7; it++) { const mid = (lo + hi) / 2; if (levelAt(ca * mid, sa * mid) < front / 4.9) lo = mid; else hi = mid; }
                            if (embers.length < 120) embers.push(particle({ x: ca * lo, y: sa * lo, z: 0.1, vx: ca * (0.8 + Math.random() * 1.6) + (Math.random() - 0.5), vy: sa * (0.8 + Math.random() * 1.6) + (Math.random() - 0.5), vz: 3 + Math.random() * 3, g: -6, drag: 0.8, size: 0.7 + Math.random() * 0.6, color: pick(['#fff1c4', '#ffd27a', '#ffb347']), born: t, life: 0.45 + Math.random() * 0.45 }));
                        }
                    }
                    g.globalCompositeOperation = 'screen';
                    for (let i = flames.length - 1; i >= 0; i--) {
                        const f = flames[i], age = (t - f.born) / f.life;
                        if (age >= 1) {
                            flames.splice(i, 1);
                            if (scorch.length < 160 && Math.random() < 0.2) scorch.push({ x: f.x, y: f.y, r: 0.5 + Math.random() * 0.5 });
                            if (smoke.length < 80 && Math.random() < 0.06) smoke.push(particle({ x: f.x, y: f.y, z: f.z, vz: 0.8 + Math.random(), drag: 0.6, size: 6 + Math.random() * 6, color: '#3d3531', alpha: 0.28, born: t, life: 1.4 }));
                            continue;
                        }
                        const d = Math.pow(f.drag, dt);
                        f.vx *= d; f.vy *= d; f.vz += (f.lift || 1.6) * dt;
                        f.x += f.vx * dt; f.y += f.vy * dt; f.z += f.vz * dt;
                        disc(f, age);
                        if (embers.length < 100 && Math.random() < 0.006) embers.push(particle({ x: f.x, y: f.y, z: f.z, vx: f.vx * 0.3 + (Math.random() - 0.5), vy: f.vy * 0.3 + (Math.random() - 0.5), vz: 1.5 + Math.random() * 2, g: -1.5, drag: 0.7, size: 0.9 + Math.random() * 0.8, color: pick(['#ffd27a', '#ff9a3c', '#ff6a1a']), born: t, life: 0.8 + Math.random() * 0.8 }));
                    }
                    g.globalCompositeOperation = 'source-over';
                    run(g, P, smoke, t, dt, 'smoke');
                    g.globalCompositeOperation = 'lighter';
                    // Sparks: a short bright streak along the way each one flies, white-hot at its head, cooling as it goes
                    for (let i = embers.length - 1; i >= 0; i--) {
                        const e = embers[i], life = (t - e.born) / e.life;
                        if (life >= 1) { embers.splice(i, 1); continue; }
                        if (life < 0) continue;
                        step(e, dt);
                        const q = P(e.x, e.y, e.z), q2 = P(e.x - e.vx * 0.05, e.y - e.vy * 0.05, e.z - e.vz * 0.05);
                        const a = 1 - life;
                        g.strokeStyle = rgba(e.color, 0.9 * a);
                        g.lineWidth = e.size * q.k;
                        g.lineCap = 'round';
                        g.beginPath(); g.moveTo(q2.x, q2.y); g.lineTo(q.x, q.y); g.stroke();
                        g.fillStyle = rgba('#fffbe8', a);
                        g.beginPath(); g.arc(q.x, q.y, e.size * 0.6 * q.k, 0, TAU); g.fill();
                    }
                } else {
                    // A 1: the fire does not catch: sparks fly out and die, a puff of grey smoke rolls out and rises
                    if (!burst && t > 0.08) {
                        burst = true;
                        for (let i = 0; i < 46; i++) {
                            const a = Math.random() * TAU, sp = 2 + Math.random() * 4;
                            embers.push(particle({ z: 1, vx: Math.cos(a) * sp, vy: Math.sin(a) * sp, vz: 1 + Math.random() * 3, g: -6, drag: 0.4, size: 0.9 + Math.random() * 0.8, color: pick(['#ffd27a', '#ff9a3c', '#ff6a1a']), born: t, life: 0.35 + Math.random() * 0.4 }));
                        }
                        for (let i = 0; i < 48; i++) {
                            const a = Math.random() * TAU, sp = 0.8 + Math.random() * 1.8, late = i > 24 ? 0.35 : 0;
                            smoke.push(particle({ x: Math.cos(a) * 0.6, y: Math.sin(a) * 0.6, z: 0.8, vx: Math.cos(a) * sp, vy: Math.sin(a) * sp, vz: 0.5 + Math.random() * 0.8, drag: 0.55, size: 7 + Math.random() * 7, color: pick(['#4f4945', '#6b6460', '#8a817a', '#3a3532']), alpha: 0.5, born: t + late + Math.random() * 0.2, life: 2 + Math.random() * 0.6 }));
                        }
                    }
                    g.globalCompositeOperation = 'source-over';
                    run(g, P, smoke, t, dt, 'smoke');
                    g.globalCompositeOperation = 'lighter';
                    run(g, P, embers, t, dt, 'dot');
                }
            };
        },

        // The Plough lights up above the die, star by star, its lines drawn between them, while little lights crackle
        // round the die; it flares, and a falling star leaves it and strikes the die in a burst of stars. A 1: the stars come out dim and fall one after another
        stardust({ g, P, fx, high }) {
            // Three stars of the handle, four of the bowl (in die radii, y up, above the die)
            const plough = [[-3.3, 1.3], [-2.25, 1.05], [-1.25, 0.75], [-0.25, 0.85], [0.05, -0.35], [1.65, -0.5], [1.85, 0.75]];
            const links = [[0, 1], [1, 2], [2, 3], [3, 4], [4, 5], [5, 6], [6, 3]];
            const sky = Array.from({ length: 36 }, () => ({ x: (Math.random() - 0.5) * 12, y: (Math.random() - 0.5) * 8, ph: Math.random() * TAU, s: 0.6 + Math.random() * 0.8 }));
            const falls = plough.map((_, i) => ({ at: 0.75 + i * 0.12, vy: 0, dy: 0 }));
            const sparks = [], pops = [];
            let struck = false, next = 0.15;
            return (t, dt) => {
                g.globalCompositeOperation = 'lighter';
                const o = P(0, 0, 1.2), u = fxUnit * o.k;
                const at = ([x, y], dy = 0) => ({ x: o.x + x * u, y: o.y - (y + 2.9) * u + dy });
                const fade = 1 - clamp01((t - (high ? 2.2 : 1.8)) / 0.6);
                // A faint sky behind
                for (const s of sky) {
                    const a = (0.25 + 0.25 * Math.sin(t * 5 + s.ph)) * clamp01(t / 0.4) * fade * (high ? 1 : 0.5);
                    g.fillStyle = rgba(fx.colors[2], a);
                    g.beginPath(); g.arc(o.x + s.x * u, o.y + s.y * u - 1.5 * u, s.s, 0, TAU); g.fill();
                }
                if (high) {
                    // The crackle: little stars popping round the die, each throwing a few sparks
                    if (t < 1.4 && t >= next) {
                        next = t + 0.09 + Math.random() * 0.08;
                        const a = Math.random() * TAU, d = 1.3 + Math.random() * 2.6, z = 0.5 + Math.random() * 2.2, color = pick(fx.colors);
                        pops.push({ x: Math.cos(a) * d, y: Math.sin(a) * d, z, born: t, color, size: 2.4 + Math.random() * 2 });
                        for (let i = 0; i < 7; i++) {
                            const b = Math.random() * TAU, sp = 1 + Math.random() * 2;
                            sparks.push(particle({ x: Math.cos(a) * d, y: Math.sin(a) * d, z, vx: Math.cos(b) * sp, vy: Math.sin(b) * sp, vz: (Math.random() - 0.3) * sp, g: -3, drag: 0.35, size: 1 + Math.random() * 0.6, color: Math.random() > 0.4 ? color : '#ffffff', born: t, life: 0.4 + Math.random() * 0.25 }));
                        }
                    }
                    for (let i = pops.length - 1; i >= 0; i--) {
                        const p = pops[i], k = (t - p.born) / 0.28;
                        if (k >= 1) { pops.splice(i, 1); continue; }
                        const q = P(p.x, p.y, p.z);
                        sparkle(g, q.x, q.y, p.size * (0.6 + 0.6 * ease(k)) * q.k, p.color, k < 0.2 ? k / 0.2 : 1 - (k - 0.2) / 0.8);
                    }
                    const flare = span(t, 1.15, 1.3, 1.4, 1.7);
                    links.forEach(([a, b], i) => {
                        const k = clamp01((t - 0.55 - i * 0.09) / 0.2);
                        if (k <= 0) return;
                        const A = at(plough[a]), B = at(plough[b]);
                        glowLine(g, [A, { x: lerp(A.x, B.x, k), y: lerp(A.y, B.y, k) }], 1.3 + flare, rgba(fx.colors[2], (0.7 + 0.3 * flare) * fade), fx.colors[2]);
                    });
                    plough.forEach((p, i) => {
                        const k = ease(clamp01((t - 0.1 - i * 0.08) / 0.2));
                        const q = at(p), tw = 0.85 + 0.15 * Math.sin(t * 9 + i);
                        sparkle(g, q.x, q.y, (3.2 + flare * 2.5) * k * (i === 6 ? 1.25 : 1), fx.colors[i % 2 ? 3 : 1], tw * k * fade);
                    });
                    // The falling star: from the end of the bowl down to the die
                    const k = clamp01((t - 1.4) / 0.3);
                    if (k > 0 && k < 1) {
                        const A = at(plough[6]);
                        const pos = (v) => ({ x: lerp(A.x, o.x, ease(v)), y: lerp(A.y, o.y, v * v) });
                        glowLine(g, Array.from({ length: 10 }, (_, i) => pos(Math.max(0, k - i * 0.035))), 3, rgba(fx.colors[0], 0.95), fx.colors[3]);
                        const h = pos(k);
                        sparkle(g, h.x, h.y, 5, fx.colors[1], 1);
                    }
                    if (k >= 1 && !struck) {
                        struck = true;
                        for (let i = 0; i < 46; i++) {
                            const a = Math.random() * TAU, sp = 2 + Math.random() * 5;
                            sparks.push(particle({ vx: Math.cos(a) * sp, vy: Math.sin(a) * sp, vz: 2 + Math.random() * 5, g: -5, drag: 0.5, size: 1.4 + Math.random() * 1.4, color: pick(fx.colors), born: t, life: 1 + Math.random() * 0.6 }));
                        }
                    }
                    const ring = clamp01((t - 1.72) / 0.9);
                    if (ring > 0 && ring < 1) line3(g, P, circle(0.8 + ease(ring) * 5.5).map(([x, y]) => [x, y, 0]), 3 * (1 - ring) + 0.5, rgba(fx.colors[3], 0.8 * (1 - ring)), fx.colors[2]);
                    hole(g, P);
                    run(g, P, sparks, t, dt, 'star');
                } else {
                    plough.forEach((p, i) => {
                        const f = falls[i];
                        if (t > f.at) { f.vy += 900 * dt; f.dy += f.vy * dt; }
                        const q = at(p, f.dy), k = clamp01((t - 0.1 - i * 0.06) / 0.2);
                        const a = k * 0.6 * fade * (1 - clamp01(f.dy / (u * 6)));
                        if (f.dy > 0) glowLine(g, [q, { x: q.x, y: q.y - Math.min(40, f.vy * 0.05) }], 1.5, rgba(fx.colors[2], a * 0.6));
                        sparkle(g, q.x, q.y, 2.4 * k, fx.colors[2], a);
                    });
                }
            };
        },

        // A snowflake of frost grows on the table round the die, its six arms branching alike; snow falls.
        // A 1: a sheet of ice forms round the die in plates, cracks along their joins and breaks apart into shards
        frost({ g, P, fx, high }) {
            const segs = [];
            const grow = (x, y, a, len, depth, t0) => {
                const x2 = x + Math.cos(a) * len, y2 = y + Math.sin(a) * len;
                segs.push({ a: [x, y], b: [x2, y2], t0, d: depth });
                if (depth < 3) {
                    grow(x2, y2, a + 0.62, len * 0.55, depth + 1, t0 + 0.12);
                    grow(x2, y2, a - 0.62, len * 0.55, depth + 1, t0 + 0.12);
                    grow(x2, y2, a, len * 0.7, depth + 1, t0 + 0.12);
                    // Twigs from the middle of the stroke too: a fuller flake
                    const mx = x + Math.cos(a) * len * 0.5, my = y + Math.sin(a) * len * 0.5;
                    grow(mx, my, a + 1.05, len * 0.32, depth + 2, t0 + 0.08);
                    grow(mx, my, a - 1.05, len * 0.32, depth + 2, t0 + 0.08);
                }
            };
            // One arm, the same six times round the die: a snowflake, not a thicket
            grow(1.25, 0, 0, 1.3, 0, 0.05);
            const arm = segs.splice(0, segs.length);
            for (let i = 0; i < 6; i++) {
                const r = turn(i / 6 * TAU);
                for (const sg of arm) segs.push({ a: r(sg.a), b: r(sg.b), t0: sg.t0, d: sg.d });
            }
            const snow = high ? Array.from({ length: 60 }, () => particle({ x: (Math.random() - 0.5) * 12, y: (Math.random() - 0.5) * 9, z: 3 + Math.random() * 5, vz: -1.2 - Math.random() * 0.8, size: 1.2 + Math.random() * 1.2, color: '#ffffff', alpha: 0.85, vs: 1, born: 0.2, life: 2.7 })) : [];
            const cracks = Array.from({ length: 9 }, (_, i) => { const a = i / 9 * TAU + Math.random() * 0.3; return jagged3([Math.cos(a) * 0.8, Math.sin(a) * 0.8, 0], [Math.cos(a) * 2.9, Math.sin(a) * 2.9, 0], 0.4, 6); });
            const shards = [], mist = [];
            let burst = false;
            // The plates of the sheet of ice: an inner and an outer ring of them, a jagged crack across each
            const N = 12, angs = Array.from({ length: N }, (_, i) => i / N * TAU + (Math.random() - 0.5) * 0.16);
            const r1 = angs.map(() => 1.85 + Math.random() * 0.45), r2 = angs.map(() => 2.7 + Math.random() * 0.45);
            const jit = () => (Math.random() - 0.5) * 0.18;
            const polar = (r, a) => [Math.cos(a) * r, Math.sin(a) * r];
            const plates = [];
            for (let i = 0; i < N; i++) {
                const j = (i + 1) % N, a0 = angs[i], a1 = angs[j] + (j === 0 ? TAU : 0), am = (a0 + a1) / 2;
                for (const pts of [
                    [polar(1.15, a0), polar(1.15 + jit(), am), polar(1.15, a1), polar(r1[j], a1), polar((r1[i] + r1[j]) / 2 + jit(), am + jit()), polar(r1[i], a0)],
                    [polar(r1[i], a0), polar((r1[i] + r1[j]) / 2 + jit(), am + jit()), polar(r1[j], a1), polar(r2[j], a1), polar((r2[i] + r2[j]) / 2 + 0.08 + jit(), am + jit()), polar(r2[i], a0)]
                ]) {
                    const cx = pts.reduce((s, p) => s + p[0], 0) / pts.length, cy = pts.reduce((s, p) => s + p[1], 0) / pts.length;
                    plates.push({ pts, cx, cy, a: Math.atan2(cy, cx), spin: (Math.random() - 0.5) * 0.8, crack: jagged3([...pts[0], 0], [...pts[3], 0], 0.25, 5), crack2: jagged3([...pts[1], 0], [...pts[4], 0], 0.3, 4) });
                }
            }
            const place = (pl, [x, y], grow, part) => {
                const c = Math.cos(pl.spin * part), sn = Math.sin(pl.spin * part), lx = x - pl.cx, ly = y - pl.cy;
                return [(pl.cx + lx * c - ly * sn) * grow + Math.cos(pl.a) * part * 0.7, (pl.cy + lx * sn + ly * c) * grow + Math.sin(pl.a) * part * 0.7];
            };
            return (t, dt) => {
                g.globalCompositeOperation = 'lighter';
                if (high) {
                    const fade = 1 - clamp01((t - 2.2) / 0.7);
                    pool(g, P, 0, 0, 4.5, rgba(fx.colors[2], 0.35 * fade), rgba(fx.colors[2], 0));
                    // One stroke for each depth of the ferns (a glow on each of hundreds of strokes is too slow)
                    for (let d = 0; d <= 3; d++) {
                        g.save();
                        g.strokeStyle = rgba(fx.colors[1], 0.85 * fade);
                        g.lineWidth = 2.2 - d * 0.45;
                        g.lineCap = 'round';
                        g.shadowColor = fx.colors[2];
                        g.shadowBlur = d < 2 ? 12 : 0;
                        g.beginPath();
                        for (const sgm of segs) {
                            if (sgm.d !== d) continue;
                            const k = clamp01((t - sgm.t0) / 0.14);
                            if (k <= 0) continue;
                            const a = P(sgm.a[0], sgm.a[1], 0), b = P(lerp(sgm.a[0], sgm.b[0], k), lerp(sgm.a[1], sgm.b[1], k), 0);
                            g.moveTo(a.x, a.y);
                            g.lineTo(b.x, b.y);
                        }
                        g.stroke();
                        g.restore();
                    }
                    hole(g, P);
                    g.globalCompositeOperation = 'lighter';
                    for (const p of snow) { p.x += Math.sin(t * 2 + p.spin) * 0.6 * dt; }
                    run(g, P, snow, t, dt, 'dot');
                } else {
                    const grow = ease(clamp01(t / 0.35)), crack = clamp01((t - 0.3) / 0.25), part = ease(clamp01((t - 0.55) / 0.3)), fade = 1 - clamp01((t - 0.72) / 0.22);
                    if (fade > 0) {
                        g.globalCompositeOperation = 'source-over';
                        for (const pl of plates) {
                            const pts = pl.pts.map(p => place(pl, p, grow, part));
                            const scr = onTable(P, pts);
                            // The thickness of the plate: its edge, a little below
                            g.fillStyle = `rgba(20,60,90,${(0.35 * fade).toFixed(3)})`;
                            path(g, scr.map(q => ({ x: q.x, y: q.y + 3 })), true); g.fill();
                            // Clear ice: pale where the light catches it, almost clear elsewhere
                            const xs = scr.map(q => q.x), ys = scr.map(q => q.y);
                            const grad = g.createLinearGradient(Math.min(...xs), Math.min(...ys), Math.max(...xs), Math.max(...ys));
                            grad.addColorStop(0, `rgba(235,250,255,${(0.5 * fade).toFixed(3)})`);
                            grad.addColorStop(0.5, `rgba(170,220,245,${(0.22 * fade).toFixed(3)})`);
                            grad.addColorStop(1, `rgba(120,190,230,${(0.32 * fade).toFixed(3)})`);
                            path(g, scr, true);
                            g.fillStyle = grad;
                            g.fill();
                            g.strokeStyle = rgba('#ffffff', (0.45 + 0.45 * crack) * fade);
                            g.lineWidth = 1 + crack * 0.6;
                            g.stroke();
                            // A bevel just inside the edge
                            const cxs = xs.reduce((a, b) => a + b, 0) / xs.length, cys = ys.reduce((a, b) => a + b, 0) / ys.length;
                            path(g, scr.map(q => ({ x: cxs + (q.x - cxs) * 0.82, y: cys + (q.y - cys) * 0.82 })), true);
                            g.strokeStyle = rgba('#ffffff', 0.22 * fade);
                            g.lineWidth = 1;
                            g.stroke();
                            if (crack > 0) {
                                for (const c of [pl.crack, pl.crack2]) {
                                    const cr = c.slice(0, Math.max(2, Math.round(c.length * crack))).map(([x, y]) => [...place(pl, [x, y], grow, part), 0.02]);
                                    line3(g, P, cr, 1, rgba('#ffffff', 0.7 * fade));
                                }
                            }
                        }
                    }
                    if (t > 0.6 && !burst) {
                        burst = true;
                        for (let i = 0; i < 40; i++) {
                            const a = Math.random() * TAU, r = 0.8 + Math.random() * 2, sp = 2 + Math.random() * 4;
                            shards.push(particle({ x: Math.cos(a) * r, y: Math.sin(a) * r, z: 0.2, vx: Math.cos(a) * sp, vy: Math.sin(a) * sp, vz: 2 + Math.random() * 4, g: -14, bounce: true, drag: 0.5, size: 1.6 + Math.random() * 1.5, vs: (Math.random() - 0.5) * 10, color: pick(fx.colors), born: t, life: 1.3 }));
                        }
                        for (let i = 0; i < 14; i++) mist.push(particle({ x: (Math.random() - 0.5) * 4, y: (Math.random() - 0.5) * 4, z: 0.3, vz: 0.5, drag: 0.6, size: 4, color: fx.colors[3], alpha: 0.25, born: t, life: 1.4 }));
                    }
                    g.globalCompositeOperation = 'source-over';
                    run(g, P, mist, t, dt, 'smoke');
                    run(g, P, shards, t, dt, 'shard');
                }
            };
        },

        // Branched lightning strikes the die from the sky four times, the scene flashing, and runs over the table in
        // crackling arcs; small arcs crawl over the die between the strikes. A 1: only small arcs crackling round the die
        storm({ g, P, fx, high }) {
            const strikes = high ? [0.05, 0.42, 0.85, 1.35] : [];
            const target = high ? [0, 0] : [2.6 + Math.random(), -2 + Math.random()];
            const sparks = [], splashes = [];
            let lines = [], at = -1, flash = 0;
            const arcs = [];
            return (t, dt) => {
                g.globalCompositeOperation = 'lighter';
                const live = strikes.find(s => t >= s && t < s + 0.2);
                if (live !== undefined) {
                    // A new shape every 60 ms while it lasts: the bolt flickers
                    if (performance.now() - at > 60) {
                        at = performance.now();
                        const q = P(target[0], target[1], high ? 1.2 : 0);
                        const from = { x: q.x + (Math.random() - 0.5) * Math.min(innerWidth, 700) * 0.35, y: -20 };
                        lines = bolt2(from, { x: q.x, y: q.y }, 0.42, 7, high ? 3 : 1);
                        if (high) for (let i = 0; i < 4; i++) {
                            const a = Math.random() * TAU, l = 2.4 + Math.random() * 2.4;
                            lines.push(...bolt2(P(0, 0, 0.3), P(Math.cos(a) * l, Math.sin(a) * l, 0), 0.5, 5, 1).map(x => (x.branch = true, x)));
                        }
                        if (sparks.length < 120) for (let i = 0; i < 10; i++) { const a = Math.random() * TAU, sp = 2 + Math.random() * 5; sparks.push(particle({ x: target[0], y: target[1], z: 0.5, vx: Math.cos(a) * sp, vy: Math.sin(a) * sp, vz: 2 + Math.random() * 4, g: -14, bounce: true, drag: 0.5, size: 1, color: pick(fx.colors), born: t, life: 0.7 })); }
                        flash = 1;
                    }
                    pool(g, P, target[0], target[1], high ? 5 : 3, rgba(fx.colors[2], 0.4), rgba(fx.colors[2], 0));
                    drawBolt(g, lines, fx, 1 - (t - live) / 0.25);
                }
                // The whole scene lights for an instant at each strike
                flash = Math.max(0, flash - dt * 7);
                if (flash > 0.01) {
                    g.fillStyle = rgba(fx.colors[1], 0.1 * flash);
                    g.fillRect(0, 0, innerWidth, innerHeight);
                }
                if (high) {
                    const k = span(t, 0.1, 0.3, 1.8, 2.5);
                    if (k > 0) {
                        pool(g, P, 0, 0, 3, rgba(fx.colors[2], 0.2 * k), rgba(fx.colors[2], 0));
                        hole(g, P);
                        if (Math.random() < 0.45) {
                            const a = Math.random() * TAU;
                            drawBolt(g, bolt2(P(Math.cos(a) * 1.05, Math.sin(a) * 1.05, 0.7), P(Math.cos(a + 1) * 1.05, Math.sin(a + 1) * 1.05, 1.1), 0.7, 4, 0), fx, 0.7 * k);
                        }
                    }
                } else {
                    // A 1: the charge fails on the die itself: small arcs crawl round it and fizzle out, a few sparks drop
                    const fade = 1 - clamp01((t - 1.4) / 0.5);
                    g.globalCompositeOperation = 'source-over';
                    pool(g, P, 0, 0, 3, `rgba(0,0,0,${(0.4 * fade).toFixed(3)})`, 'rgba(0,0,0,0)');
                    g.globalCompositeOperation = 'lighter';
                    const crackle = t < 1.4 ? (t < 0.6 ? 0.5 : 0.25) : 0;
                    if (Math.random() < crackle) {
                        const a = Math.random() * TAU, r = 1.1 + Math.random() * 0.3, b = a + 0.7 + Math.random() * 0.8;
                        arcs.push({ lines: bolt2(P(Math.cos(a) * r, Math.sin(a) * r, 0.5 + Math.random() * 0.9), P(Math.cos(b) * r, Math.sin(b) * r, 0.5 + Math.random() * 0.9), 0.6, 4, 1), born: t });
                    }
                    for (let i = arcs.length - 1; i >= 0; i--) {
                        const k = (t - arcs[i].born) / 0.12;
                        if (k >= 1) { arcs.splice(i, 1); continue; }
                        drawBolt(g, arcs[i].lines, fx, (1 - k * 0.6) * fade);
                    }
                    if (sparks.length < 40 && Math.random() < 0.3 * crackle) {
                        const a = Math.random() * TAU;
                        sparks.push(particle({ x: Math.cos(a) * 1.1, y: Math.sin(a) * 1.1, z: 1, vx: Math.cos(a) * 1.5, vy: Math.sin(a) * 1.5, vz: 1, g: -10, drag: 0.5, size: 1, color: pick(fx.colors), born: t, life: 0.5 }));
                    }
                }
                run(g, P, sparks, t, dt, 'dot');
            };
        },

        // The dead answer: souls rise out of the table round the die, pale violet wisps of light with long tails that sway
        // and spiral upward through a low mist, shedding motes, and fade into the dark. A 1: fissures open in the ground,
        // dark and lit violet from below, and the souls are dragged down into them, bone chips flying
        bone({ g, P, fx, high }) {
            const pale = '#f6efff', mid = '#c9a8ff', tail = '#8a5cf0';
            const count = high ? 9 : 6;
            const souls = Array.from({ length: count }, (_, i) => ({
                a: i / count * TAU + Math.random() * 0.5, r: 1.5 + Math.random() * 1.5, at: 0.05 + i * (high ? 0.11 : 0.08) + Math.random() * 0.08,
                spin: (Math.random() > 0.5 ? 1 : -1) * (0.8 + Math.random() * 0.6), rise: 1.5 + Math.random() * 0.9, sway: Math.random() * TAU, trail: []
            }));
            const mist = Array.from({ length: 14 }, () => ({ a: Math.random() * TAU, d: 0.9 + Math.random() * 3.2, s: 1.3 + Math.random() * 1.2, ph: Math.random() * TAU }));
            const motes = [], chips = [];
            // The fissures: wide by the die, closing to a point, a smaller one forking off each
            const cracks = [];
            if (!high) for (let i = 0; i < 7; i++) {
                const a = i / 7 * TAU + Math.random() * 0.4;
                const main = jagged3([Math.cos(a) * 0.9, Math.sin(a) * 0.9, 0], [Math.cos(a) * 3.3, Math.sin(a) * 3.3, 0], 0.45, 9);
                cracks.push({ pts: main, a, w: 0.24 });
                const from = main[4], b = a + (Math.random() > 0.5 ? 0.6 : -0.6);
                cracks.push({ pts: jagged3(from, [from[0] + Math.cos(b) * 1.1, from[1] + Math.sin(b) * 1.1, 0], 0.4, 5), a: b, w: 0.11, late: 0.12 });
            }
            let chipped = false;
            // Where a soul is, u seconds after it left the ground (or, on a 1, after it started down)
            const soulAt = (sl, u) => {
                if (high) {
                    const a = sl.a + sl.spin * u, r = sl.r * (1 - 0.3 * Math.min(1, u)) + 0.25 * Math.sin(u * 3 + sl.sway);
                    return [Math.cos(a) * r, Math.sin(a) * r, 0.15 + sl.rise * u + 0.25 * Math.sin(u * 4 + sl.sway)];
                }
                const a = sl.a - sl.spin * u * 1.6, r = sl.r * Math.max(0.15, 1 - u * 0.7);
                return [Math.cos(a) * r, Math.sin(a) * r, Math.max(-0.4, 3 - u * 3.4)];
            };
            return (t, dt) => {
                const fade = 1 - clamp01((t - (high ? 2.2 : 1.6)) / 0.6);
                // A low mist, drifting
                g.globalCompositeOperation = 'screen';
                for (const m of mist) {
                    const q = P(Math.cos(m.a + t * 0.15) * m.d, Math.sin(m.a + t * 0.15) * m.d, 0.1);
                    stamp(g, q, m.s * fxUnit * q.k, tail, 0.06 * fade * clamp01(t / 0.5) * (0.7 + 0.3 * Math.sin(t * 2 + m.ph)));
                }
                if (!high) {
                    g.globalCompositeOperation = 'source-over';
                    pool(g, P, 0, 0, 3.6, `rgba(0,0,0,${(0.5 * fade).toFixed(3)})`, 'rgba(0,0,0,0)');
                    hole(g, P);
                    g.globalCompositeOperation = 'lighter';
                    g.globalCompositeOperation = 'source-over';
                    for (const c of cracks) {
                        const ck = clamp01((t - (c.late || 0)) / 0.35);
                        if (ck <= 0) continue;
                        const n = Math.max(2, Math.round(c.pts.length * ck)), nx = -Math.sin(c.a), ny = Math.cos(c.a);
                        const L = [], R = [];
                        for (let i = 0; i < n; i++) {
                            const [x, y] = c.pts[i], w = c.w * (1 - i / (c.pts.length - 1)) * (0.4 + 0.6 * ck) + 0.01;
                            L.push([x + nx * w, y + ny * w]);
                            R.push([x - nx * w, y - ny * w]);
                        }
                        // Dark inside, a violet light from deep below along the lips
                        g.fillStyle = `rgba(8,3,16,${(0.95 * fade).toFixed(3)})`;
                        path(g, onTable(P, [...L, ...R.slice().reverse()]), true);
                        g.fill();
                        g.globalCompositeOperation = 'lighter';
                        glowLine(g, onTable(P, L), 1.1, rgba(mid, 0.75 * fade), tail);
                        glowLine(g, onTable(P, R), 1.1, rgba(mid, 0.75 * fade), tail);
                        g.globalCompositeOperation = 'source-over';
                    }
                    g.globalCompositeOperation = 'lighter';
                    if (t > 0.1 && !chipped) {
                        chipped = true;
                        for (let i = 0; i < 16; i++) { const a = Math.random() * TAU, sp = 1 + Math.random() * 3; chips.push(particle({ z: 0.6, vx: Math.cos(a) * sp, vy: Math.sin(a) * sp, vz: 3 + Math.random() * 3, g: -14, bounce: true, drag: 0.5, size: 1.4, vs: 8, color: fx.colors[3], born: t, life: 1.6 })); }
                    }
                }
                g.globalCompositeOperation = 'screen';
                for (const sl of souls) {
                    if (t < sl.at) continue;
                    const u = t - sl.at;
                    const life = high ? 1 - clamp01((u - 1.4) / 0.7) : 1 - clamp01((u - 0.95) / 0.25);
                    if (life <= 0) continue;
                    sl.trail.unshift(soulAt(sl, u));
                    if (sl.trail.length > 34) sl.trail.pop();
                    const appear = clamp01(u / 0.35) * life * fade;
                    // The tail: where it has been, thinner and fainter further back
                    for (let k = sl.trail.length - 1; k >= 1; k--) {
                        const v = k / 34, q = P(...sl.trail[k]);
                        stamp(g, q, (0.46 - v * 0.38) * fxUnit * q.k, v < 0.3 ? mid : tail, (1 - v) * 0.17 * appear);
                    }
                    // The head: a pale heart in a soft halo, flickering
                    const h = P(...sl.trail[0]), fl = 0.8 + 0.2 * Math.sin(t * 11 + sl.sway);
                    stamp(g, h, 1 * fxUnit * h.k, tail, 0.16 * appear * fl);
                    stamp(g, h, 0.45 * fxUnit * h.k, mid, 0.35 * appear * fl);
                    stamp(g, h, 0.2 * fxUnit * h.k, pale, 0.85 * appear * fl);
                    if (high && motes.length < 120 && Math.random() < 0.35 * life) {
                        const [x, y, z] = sl.trail[Math.min(sl.trail.length - 1, 3)];
                        motes.push(particle({ x, y, z, vx: (Math.random() - 0.5) * 0.5, vy: (Math.random() - 0.5) * 0.5, vz: 0.2 + Math.random() * 0.4, drag: 0.8, size: 0.7 + Math.random() * 0.7, color: Math.random() > 0.5 ? pale : mid, alpha: 0.65, born: t, life: 0.6 + Math.random() * 0.6 }));
                    }
                }
                g.globalCompositeOperation = 'lighter';
                run(g, P, motes, t, dt, 'dot');
                if (!high) {
                    g.globalCompositeOperation = 'source-over';
                    run(g, P, chips, t, dt, 'shard');
                }
            };
        },

        // The hoard spills: a fountain of gold coins and gems rains on the table and glints.
        // A 1: fool's gold: the coins tarnish as they land and crumble to dust
        hoard({ g, P, fx, high }) {
            const coins = [], glints = [];
            const gems = ['#ff4d6d', '#4dabf7', '#51cf66', '#cc5de8'];
            const copper = [];
            let spat = false;
            return (t, dt) => {
                g.globalCompositeOperation = 'lighter';
                if (high) {
                    pool(g, P, 0, 0, 5, rgba(fx.colors[1], 0.4 * span(t, 0, 0.3, 1.8, 2.8)), rgba(fx.colors[1], 0));
                    if (t < 1 && coins.length < 150) {
                        for (let i = 0; i < 5; i++) {
                            const a = Math.random() * TAU, sp = 1 + Math.random() * 3.5, gem = Math.random() < 0.15;
                            coins.push(particle({ z: 1.2, vx: Math.cos(a) * sp, vy: Math.sin(a) * sp, vz: 9 + Math.random() * 6, g: -22, bounce: true, drag: 0.6, size: gem ? 1.8 : 2.6 + Math.random() * 1.2, vs: (Math.random() - 0.5) * 8, color: gem ? pick(gems) : pick(fx.colors.slice(1, 3)), style: gem ? 'shard' : 'coin', born: t, life: 2.9 - t }));
                        }
                    }
                    g.globalCompositeOperation = 'source-over';
                    run(g, P, coins, t, dt, 'coin');
                    g.globalCompositeOperation = 'lighter';
                    if (t > 0.6 && coins.length && Math.random() < 0.5) { const c = pick(coins); if (c.z < 0.1) glints.push(particle({ x: c.x, y: c.y, z: 0.2, size: 2.8, color: '#ffffff', born: t, life: 0.35 })); }
                    run(g, P, glints, t, dt, 'star');
                } else {
                    // A 1: fool's gold: a spurt of coins that tarnish as they land, dulling to a grey-green, and crumble to dust
                    if (!spat && t > 0.05) {
                        spat = true;
                        for (let i = 0; i < 26; i++) {
                            const a = Math.random() * TAU, sp = 0.8 + Math.random() * 1.8;
                            copper.push(particle({ z: 1.2, vx: Math.cos(a) * sp, vy: Math.sin(a) * sp, vz: 6 + Math.random() * 4, g: -22, bounce: true, drag: 0.6, size: 2.4 + Math.random(), vs: (Math.random() - 0.5) * 8, color: '#e0b040', style: 'coin', born: t, life: 2.4 }));
                        }
                    }
                    for (const c of copper) {
                        if (c.style !== 'coin') continue;
                        if (c.landed === undefined && c.z <= 0.05 && t - c.born > 0.3) c.landed = t;
                        if (c.landed === undefined) continue;
                        const k = clamp01((t - c.landed) / 0.6);
                        c.color = mixHex('#e0b040', '#6f7360', k);
                        if (k >= 1 && !c.crumbled) {
                            c.crumbled = true;
                            c.life = t - c.born;
                            for (let i = 0; i < 6; i++) copper.push(particle({ x: c.x, y: c.y, z: 0.1, vx: (Math.random() - 0.5) * 1.2, vy: (Math.random() - 0.5) * 1.2, vz: 0.8 + Math.random(), g: -6, drag: 0.6, size: 0.9 + Math.random() * 0.6, color: pick(['#6f7360', '#585b4c', '#8a8b78']), style: 'shard', born: t, life: 0.6 + Math.random() * 0.4 }));
                        }
                    }
                    g.globalCompositeOperation = 'source-over';
                    pool(g, P, 0, 0, 2.6, `rgba(20,18,10,${(0.4 * span(t, 0, 0.4, 1.8, 2.3)).toFixed(3)})`, 'rgba(20,18,10,0)');
                    run(g, P, copper.filter(c => c.style === 'coin'), t, dt, 'coin');
                    run(g, P, copper.filter(c => c.style === 'shard'), t, dt, 'shard');
                    for (let i = copper.length - 1; i >= 0; i--) if (t - copper[i].born >= copper[i].life) copper.splice(i, 1);
                }
            };
        },

        // The eye of the abyss opens on the table round the die, looks about, drawing the light in, and closes.
        // A 1: darkness spreads under the die and tentacles of shadow creep out of it across the table towards the die, curling
        abyss({ g, P, fx, high }) {
            const rot = Math.random() * TAU, L = 4.6, H = 1.9;
            const motes = Array.from({ length: 60 }, () => ({ a: Math.random() * TAU, r: 5 + Math.random() * 5, z: 0.2 + Math.random() * 2, s: 1 + Math.random() * 1.5 }));
            const tendrils = Array.from({ length: 9 }, (_, i) => ({ a: i / 9 * TAU + Math.random() * 0.3, h: 1.5 + Math.random() * 2, ph: Math.random() * TAU }));
            return (t, dt) => {
                if (high) {
                    const open = ease(span(t, 0.1, 0.55, 2.0, 2.5));
                    const lid = (sign) => Array.from({ length: 25 }, (_, i) => { const x = -L + i / 24 * 2 * L; return [x, sign * H * (1 - (x / L) ** 2) * open]; }).map(turn(rot));
                    const upper = lid(1), lower = lid(-1).reverse();
                    const eye = onTable(P, [...upper, ...lower]);
                    // Light drawn into the eye
                    g.globalCompositeOperation = 'lighter';
                    for (const m of motes) {
                        m.a += 2.2 * dt;
                        m.r = Math.max(0, m.r - (2 + (6 - m.r) * 0.8) * dt * (t < 2 ? 1 : 0));
                        if (m.r > 0.3) drawParticle(g, P(Math.cos(m.a) * m.r, Math.sin(m.a) * m.r, m.z * m.r / 8), particle({ size: m.s, color: fx.colors[0], alpha: 0.9 }), 'dot', 0);
                    }
                    if (open > 0.02) {
                        g.globalCompositeOperation = 'source-over';
                        g.fillStyle = 'rgba(2,0,8,0.92)';
                        path(g, eye, true); g.fill();
                        g.save();
                        path(g, eye, true); g.clip();
                        const look = [Math.sin(t * 2.4) * 0.9, Math.cos(t * 1.7) * 0.3];
                        const [ix, iy] = turn(rot)(look);
                        g.globalCompositeOperation = 'lighter';
                        pool(g, P, ix, iy, 1.7, rgba(fx.colors[0], 0.95), rgba(fx.colors[1], 0.2));
                        line3(g, P, circle(1.7, 40).map(shift(ix, iy)).map(([x, y]) => [x, y, 0]), 2, rgba(fx.colors[3], 0.9), fx.colors[1]);
                        g.globalCompositeOperation = 'source-over';
                        g.fillStyle = '#000';
                        const slit = Array.from({ length: 21 }, (_, i) => { const a = i / 20 * TAU; return [Math.cos(a) * 0.32, Math.sin(a) * 1.35]; }).map(turn(rot)).map(shift(ix, iy));
                        path(g, onTable(P, slit), true); g.fill();
                        g.restore();
                        g.globalCompositeOperation = 'lighter';
                        glowLine(g, onTable(P, upper), 2.5, rgba(fx.colors[0], 0.9), fx.colors[1]);
                        glowLine(g, onTable(P, lower), 2.5, rgba(fx.colors[0], 0.9), fx.colors[1]);
                        // Lashes: curved, thick at the root and fine at the tip, curling outward from the upper lid
                        g.globalCompositeOperation = 'source-over';
                        g.fillStyle = rgba(fx.dark, 0.95);
                        const out = turn(rot)([0, 1]), along = turn(rot)([1, 0]);
                        for (let i = 2; i < 23; i += 2) {
                            const [x, y] = upper[i], side = (i - 12) / 12, len = (0.7 + 0.35 * (1 - Math.abs(side))) * open;
                            const A = P(x, y, 0);
                            const C = P(x + out[0] * len * 0.6 + along[0] * side * 0.25, y + out[1] * len * 0.6 + along[1] * side * 0.25, 0.15);
                            const T = P(x + out[0] * len + along[0] * side * 0.6, y + out[1] * len + along[1] * side * 0.6, 0.3);
                            const dxs = C.x - A.x, dys = C.y - A.y, l = Math.hypot(dxs, dys) || 1, w = 2.2;
                            g.beginPath();
                            g.moveTo(A.x - dys / l * w, A.y + dxs / l * w);
                            g.quadraticCurveTo(C.x, C.y, T.x, T.y);
                            g.quadraticCurveTo(C.x, C.y, A.x + dys / l * w, A.y - dxs / l * w);
                            g.closePath();
                            g.fill();
                        }
                        hole(g, P);
                    }
                } else {
                    const grow = ease(clamp01(t / 0.6)), fade = 1 - clamp01((t - 1.6) / 0.6);
                    g.globalCompositeOperation = 'source-over';
                    // One dark circle opens round the die, a violet rim at its edge
                    const D = 0.6 + grow * 1.8;
                    pool(g, P, 0, 0, D, `rgba(0,0,0,${(0.92 * fade).toFixed(3)})`, `rgba(0,0,0,${(0.55 * fade).toFixed(3)})`);
                    g.globalCompositeOperation = 'lighter';
                    pool(g, P, 0, 0, D * 1.25, rgba(fx.colors[2], 0), rgba(fx.colors[1], 0.14 * fade));
                    line3(g, P, circle(D, 64).map(([x, y]) => [x, y, 0]), 1.5, rgba(fx.colors[0], 0.6 * fade), fx.colors[1]);
                    hole(g, P);
                    const gate = 1;
                    const reach = span(t, 0.3, 0.8, 1.2, 1.8);
                    const r = 1.6;
                    // How far along its length a tentacle has come out: it grows from the root, then draws back
                    const out = ease(span(t, 0.3, 0.95, 1.25, 1.85));
                    const shapes = out < 0.03 ? [] : tendrils.map(td => {
                        const pts = Array.from({ length: 18 }, (_, i) => {
                            const u = i / 17 * out, curl = (Math.sin(t * 2.6 + td.ph + u * 4) * 0.45 + u * u * 0.8) * u;
                            const rr = lerp(r, 4, u);
                            return [Math.cos(td.a) * rr - Math.sin(td.a) * curl, Math.sin(td.a) * rr + Math.cos(td.a) * curl, 0.05 + 0.25 * u];
                        });
                        return { pts, y: P(...pts[0]).y };
                    }).sort((u, w) => u.y - w.y);
                    for (const { pts } of shapes) {
                        const q = pts.map(p => P(...p)), L = [], R = [];
                        for (let i = 0; i < q.length; i++) {
                            const a = q[Math.max(0, i - 1)], b = q[Math.min(q.length - 1, i + 1)];
                            const dx = b.x - a.x, dy = b.y - a.y, l = Math.hypot(dx, dy) || 1, w = (0.34 * (0.45 + 0.55 * out) * Math.pow(1 - i / (q.length - 1), 0.9) + 0.015) * fxUnit * q[i].k;
                            L.push({ x: q[i].x - dy / l * w, y: q[i].y + dx / l * w });
                            R.push({ x: q[i].x + dy / l * w, y: q[i].y - dx / l * w });
                        }
                        g.globalCompositeOperation = 'source-over';
                        // Faded only at the root, so it rises out of the dark; full to the tip
                        const q0 = q[0], q1 = q[Math.min(q.length - 1, 5)];
                        const body = g.createLinearGradient(q0.x, q0.y, q1.x, q1.y);
                        body.addColorStop(0, 'rgba(10,5,20,0)');
                        body.addColorStop(1, `rgba(10,5,20,${(0.95 * fade).toFixed(3)})`);
                        path(g, [...L, ...R.reverse()], true);
                        g.fillStyle = body;
                        g.fill();
                        R.reverse();
                        const rim = g.createLinearGradient(q0.x, q0.y, q1.x, q1.y);
                        rim.addColorStop(0, rgba(fx.colors[0], 0));
                        rim.addColorStop(1, rgba(fx.colors[0], 0.8 * fade));
                        // The violet light runs along the two sides only, never across the root
                        g.save();
                        g.strokeStyle = rim;
                        g.shadowColor = fx.colors[1];
                        g.shadowBlur = 8;
                        g.lineWidth = 1.4;
                        for (const side of [L, R]) { path(g, side, false); g.stroke(); }
                        g.restore();
                    }
                }
            };
        },

        // The wood wakes: vines curl out of the die across the table and small flowers bloom along them, fireflies dancing.
        // A 1: wilted petals drift down and the fireflies go out
        fey({ g, P, fx, high }) {
            const vines = Array.from({ length: 6 }, (_, i) => ({ a: i / 6 * TAU + Math.random() * 0.3, dir: Math.random() > 0.5 ? 1 : -1, len: 3 + Math.random() * 1.5 }));
            const vinePt = (v, u) => { const r = 0.6 + u * v.len, a = v.a + v.dir * u * 1.6; return [Math.cos(a) * r, Math.sin(a) * r]; };
            const petals = ['#ffe5f4', '#ffd1ea', '#fff7c2', '#f0abfc'];
            const flies = Array.from({ length: 22 }, () => ({ a: Math.random() * TAU, r: 1.5 + Math.random() * 3.5, z: 0.6 + Math.random() * 2.5, av: (Math.random() > 0.5 ? 1 : -1) * (0.8 + Math.random() * 1.4), ph: Math.random() * TAU, out: 0.4 + Math.random() * 1.2 }));
            const falling = high ? [] : Array.from({ length: 11 }, () => { const a = Math.random() * TAU, d = 0.9 + Math.random() * 2.1; return { x: Math.cos(a) * d, y: Math.sin(a) * d, z: 2.5 + Math.random() * 2.5, v: 1.3 + Math.random() * 0.7, ph: Math.random() * TAU, c: pick(['#a0522d', '#b7791f', '#8a8f3a', '#7c4a26', '#c08a3e']), rot: Math.random() * TAU }; });
            const petal = (cx, cy, a, len, wid) => Array.from({ length: 13 }, (_, i) => { const u = i / 12 * TAU; return [Math.cos(u) * len * 0.5 + len * 0.5, Math.sin(u) * wid]; }).map(turn(a)).map(shift(cx, cy));
            // A petal narrow at the heart and round at the tip
            const petalShape = (cx, cy, a, len, wid) => Array.from({ length: 17 }, (_, i) => { const th = i / 16 * TAU, u = (1 - Math.cos(th)) / 2; return [u * len, Math.sin(th) * wid * (0.3 + 0.7 * u)]; }).map(turn(a)).map(shift(cx, cy));
            // A leaf: pointed at both ends, its width seen through how far it has turned as it falls
            const leafShape = (cx, cy, a, len, wid, flip) => {
                const top = [], bottom = [];
                for (let i = 0; i <= 12; i++) { const u = i / 12, w = wid * Math.pow(Math.sin(Math.PI * u), 0.85) * flip; top.push([u * len - len / 2, w]); bottom.push([u * len - len / 2, -w * 0.9]); }
                return [...top, ...bottom.reverse()].map(turn(a)).map(shift(cx, cy));
            };
            const blooms = [{ base: '#d9468f', tip: '#ffd6ec' }, { base: '#e8890b', tip: '#fff1bf' }, { base: '#8b5cf6', tip: '#ede4ff' }];
            const flower = (x, y, size, rot, kind) => {
                const c = P(x, y, 0.05), R = size * fxUnit * c.k;
                const grad = g.createRadialGradient(c.x, c.y, 0, c.x, c.y, R * 1.05);
                grad.addColorStop(0, kind.base);
                grad.addColorStop(1, kind.tip);
                for (let k = 0; k < 5; k++) {
                    path(g, onTable(P, petalShape(x, y, k / 5 * TAU + rot, size, size * 0.5)), true);
                    g.fillStyle = grad;
                    g.fill();
                    g.strokeStyle = 'rgba(90,30,70,0.35)';
                    g.lineWidth = 0.8;
                    g.stroke();
                }
                g.fillStyle = '#f5c542';
                g.beginPath(); g.arc(c.x, c.y, R * 0.26, 0, TAU); g.fill();
                g.fillStyle = 'rgba(140,80,0,0.55)';
                for (let k = 0; k < 5; k++) { const a = k / 5 * TAU + rot; g.beginPath(); g.arc(c.x + Math.cos(a) * R * 0.12, c.y + Math.sin(a) * R * 0.12, Math.max(0.6, R * 0.04), 0, TAU); g.fill(); }
            };
            return (t, dt) => {
                const fade = 1 - clamp01((t - (high ? 2.3 : 1.7)) / 0.6);
                if (high) {
                    g.globalCompositeOperation = 'source-over';
                    const grow = ease(clamp01((t - 0.05) / 0.9));
                    for (const v of vines) {
                        const pts = Array.from({ length: 20 }, (_, i) => vinePt(v, i / 19 * grow));
                        glowLine(g, onTable(P, pts), 2.6, rgba('#3f6b22', 0.95 * fade));
                        for (let i = 4; i < 20; i += 5) {
                            if (i / 19 > grow) break;
                            const [x, y] = pts[i], a = v.a + v.dir * (i / 19) * 1.6 + (i % 2 ? 1.2 : -1.2);
                            g.fillStyle = rgba('#5c9a2e', 0.95 * fade);
                            path(g, onTable(P, petal(x, y, a, 0.6, 0.18)), true); g.fill();
                        }
                        // Small flowers along the vine and at its end, opening
                        [[0.5, 0.26, 0.55], [0.78, 0.3, 0.7], [1, 0.4, 0.85]].forEach(([along, size, delay], n) => {
                            const bloom = ease(clamp01((t - delay - v.a * 0.02) / 0.45));
                            if (bloom <= 0 || along > grow + 0.001) return;
                            const [x, y] = vinePt(v, along);
                            g.globalAlpha = Math.min(1, fade * 1.2);
                            flower(x, y, size * bloom, v.a + t * 0.3, blooms[(n + Math.round(v.a * 3)) % blooms.length]);
                            g.globalAlpha = 1;
                        });
                    }
                    hole(g, P);
                }
                g.globalCompositeOperation = 'lighter';
                for (const f of high ? flies : flies.slice(0, 6)) {
                    f.a += f.av * dt;
                    const on = high ? fade : clamp01(1 - (t - f.out) / 0.3);
                    if (on <= 0) continue;
                    const z = f.z + Math.sin(t * 3 + f.ph) * 0.4 + (high ? t * 0.3 : 0);
                    const a = (0.5 + 0.5 * Math.abs(Math.sin(t * 8 + f.ph))) * on * (high ? 1 : 0.5);
                    blob(g, P(Math.cos(f.a) * f.r, Math.sin(f.a) * f.r, z), 0.3, fx.colors[0], a);
                }
                if (!high) {
                    g.globalCompositeOperation = 'source-over';
                    for (const p of falling) {
                        p.z = Math.max(0, p.z - p.v * dt);
                        const aloft = p.z > 0, sway = aloft ? Math.sin(t * 2.6 + p.ph) * 0.6 : 0;
                        if (aloft) p.x += Math.cos(t * 2.6 + p.ph) * 0.5 * dt;
                        const flip = aloft ? Math.max(0.15, Math.abs(Math.cos(t * 3.2 + p.ph))) : 1, a = p.rot + (aloft ? Math.sin(t * 1.7 + p.ph) * 0.9 : 0);
                        const shape = leafShape(p.x + sway, p.y, a, 0.55, 0.18, flip);
                        g.fillStyle = rgba(p.c, 0.95 * fade);
                        path(g, onTable(P, shape, p.z), true); g.fill();
                        g.strokeStyle = rgba('#3b2a1a', 0.5 * fade);
                        g.lineWidth = 0.8;
                        g.stroke();
                        // The midrib
                        const ends = [[-0.27, 0], [0.27, 0]].map(turn(a)).map(shift(p.x + sway, p.y));
                        glowLine(g, onTable(P, ends, p.z), 0.8, rgba('#3b2a1a', 0.55 * fade));
                    }
                }
            };
        },

        // Acid eats into the table: a pool spreads slowly out of the die, a few bubbles swell and burst, thin fumes rise.
        // A 1: the potion turns: green smoke pours out of the die and rises, swirling
        acid({ g, P, fx, high }) {
            const bubbles = [], fumes = [], drops = [];
            const size = high ? 3.4 : 1.8;
            if (high) for (let i = 0; i < 9; i++) { const a = Math.random() * TAU, sp = 1.5 + Math.random() * 2.5; drops.push(particle({ z: 1, vx: Math.cos(a) * sp, vy: Math.sin(a) * sp, vz: 3 + Math.random() * 3, g: -18, drag: 0.5, size: 1.2 + Math.random() * 0.8, color: pick(fx.colors), alpha: 0.8, born: 0, life: 0.9 })); }
            const blobAt = (r, t) => Array.from({ length: 49 }, (_, i) => { const a = i / 48 * TAU; const k = 1 + 0.05 * Math.sin(5 * a + t * 1.2) + 0.025 * Math.sin(9 * a - t * 1.6); return [Math.cos(a) * r * k, Math.sin(a) * r * k]; });
            const plume = [];
            if (!high) return (t, dt) => {
                // A 1: the potion turns: thick green smoke pours out of the die, rolls over its edges and rises, swirling,
                // thinning as it goes; a faint sickly glow under it
                const fade = 1 - clamp01((t - 1.9) / 0.6);
                const pour = span(t, 0.05, 0.25, 1.1, 1.5);
                g.globalCompositeOperation = 'lighter';
                pool(g, P, 0, 0, 1.8, rgba(fx.colors[2], 0.18 * pour * fade), rgba(fx.colors[2], 0));
                const n = pour > 0 ? Math.round(3 * pour * Math.min(4, dt * 60)) : 0;
                for (let i = 0; i < n; i++) {
                    const a = Math.random() * TAU, sp = 0.5 + Math.random() * 0.7;
                    // Three depths of smoke: dark, heavy billows low down, mid greens, and pale wisps on top catching the light
                    const layer = Math.random() < 0.4 ? 0 : Math.random() < 0.6 ? 1 : 2;
                    const tone = [['#14280a', '#1f3a0e', '#2a4a12'], ['#4f7a1e', '#6f9a2a', '#5e8a24'], ['#b6dc6a', '#d4f08a', '#9fcf4a']][layer];
                    const k = [1.25, 1, 0.75][layer];
                    plume.push({ layer, x: Math.cos(a) * 0.7, y: Math.sin(a) * 0.7, z: 0.9 + Math.random() * 0.4, vx: Math.cos(a) * sp * (0.7 + layer * 0.25), vy: Math.sin(a) * sp * (0.7 + layer * 0.25), vz: 1.1 + Math.random() * 0.9, born: t, life: (1.3 + Math.random() * 0.6) * (1.1 - layer * 0.12), s: (0.4 + Math.random() * 0.3) * k, ph: Math.random() * TAU, c: pick(tone) });
                }
                // Dark layer first, pale wisps last, so the smoke has depth
                plume.sort((u, w) => u.layer - w.layer);
                for (let i = plume.length - 1; i >= 0; i--) if ((t - plume[i].born) / plume[i].life >= 1) plume.splice(i, 1);
                for (let i = 0; i < plume.length; i++) {
                    const p = plume[i], age = (t - p.born) / p.life;
                    g.globalCompositeOperation = p.layer === 2 ? 'screen' : 'source-over';
                    // It swirls as it rises and spreads out
                    // Curling round the die as it spreads, in wisps
                    const tx = -p.y, ty = p.x, tl = Math.hypot(tx, ty) || 1;
                    p.x += (p.vx + tx / tl * 0.7 + Math.sin(t * 3 + p.ph) * 0.2) * dt;
                    p.y += (p.vy + ty / tl * 0.7 + Math.cos(t * 3 + p.ph) * 0.2) * dt;
                    p.z += p.vz * dt;
                    p.vz *= Math.pow(0.6, dt);
                    const q = P(p.x, p.y, p.z), r = p.s * (1 + age * 1.8) * fxUnit * q.k;
                    const a = (age < 0.15 ? age / 0.15 : 1) * (1 - age) * [0.7, 0.55, 0.4][p.layer] * fade;
                    const grad = g.createRadialGradient(q.x, q.y, 0, q.x, q.y, r);
                    grad.addColorStop(0, rgba(p.c, a));
                    grad.addColorStop(1, rgba(p.c, 0));
                    g.fillStyle = grad;
                    g.beginPath(); g.arc(q.x, q.y, r, 0, TAU); g.fill();
                }
            };
            return (t, dt) => {
                const r = size * ease(clamp01(t / 0.6)) * (high ? 1 : 1 - clamp01((t - 0.9) / 0.9) * 0.3);
                const fade = 1 - clamp01((t - (high ? 2.3 : 1.7)) / 0.5);
                const dry = high ? 0 : clamp01((t - 0.6) / 1);
                if (r > 0.05) {
                    g.globalCompositeOperation = 'source-over';
                    g.fillStyle = `rgba(10,20,4,${(0.35 * fade).toFixed(3)})`;
                    path(g, onTable(P, blobAt(r, t)), true); g.fill();
                    g.globalCompositeOperation = 'lighter';
                    g.save(); path(g, onTable(P, blobAt(r, t)), true); g.clip();
                    pool(g, P, 0, 0, r * 1.2, rgba(fx.colors[2], (0.22 - dry * 0.18) * fade), rgba(fx.colors[2], 0.06 * fade));
                    g.restore();
                    glowLine(g, onTable(P, blobAt(r, t)), 1.6, rgba(fx.colors[1], (0.6 - dry * 0.5) * fade));
                    hole(g, P);
                }
                // Bubbles swell out of the pool and pop
                if (t < (high ? 2.1 : 1) && Math.random() < (high ? 0.45 : 0.12) * Math.min(4, dt * 60)) {
                    const a = Math.random() * TAU, d = Math.sqrt(Math.random()) * r * 0.85;
                    bubbles.push({ x: Math.cos(a) * d, y: Math.sin(a) * d, s: 0.25 + Math.random() * 0.4, born: t });
                }
                g.globalCompositeOperation = 'lighter';
                for (let i = bubbles.length - 1; i >= 0; i--) {
                    const bb = bubbles[i], k = (t - bb.born) / 0.5;
                    if (k >= 1) { bubbles.splice(i, 1); continue; }
                    if (k < 0.8) {
                        // A bubble domes up out of the acid: clear green, a bright rim, a glint
                        const sw = ease(k / 0.8), q = P(bb.x, bb.y, bb.s * sw * 0.8), rr = bb.s * (0.4 + 0.6 * sw) * fxUnit * q.k;
                        g.globalCompositeOperation = 'source-over';
                        const grad = g.createRadialGradient(q.x - rr * 0.3, q.y - rr * 0.3, rr * 0.1, q.x, q.y, rr);
                        grad.addColorStop(0, rgba(fx.colors[0], 0.25 * fade));
                        grad.addColorStop(0.75, rgba(fx.colors[1], 0.3 * fade));
                        grad.addColorStop(1, rgba(fx.colors[0], 0.75 * fade));
                        g.fillStyle = grad;
                        g.beginPath(); g.arc(q.x, q.y, rr, 0, TAU); g.fill();
                        g.fillStyle = rgba('#ffffff', 0.7 * fade);
                        g.beginPath(); g.arc(q.x - rr * 0.35, q.y - rr * 0.4, rr * 0.18, 0, TAU); g.fill();
                        g.globalCompositeOperation = 'lighter';
                    } else if (!bb.popped) {
                        // It pops: a few tiny drops fly out of it
                        bb.popped = true;
                        for (let n = 0; n < 6; n++) { const a = Math.random() * TAU, sp = 0.8 + Math.random() * 1.4; drops.push(particle({ x: bb.x, y: bb.y, z: bb.s * 0.8, vx: Math.cos(a) * sp, vy: Math.sin(a) * sp, vz: 1.5 + Math.random() * 2, g: -14, drag: 0.6, size: 0.6 + Math.random() * 0.5, color: pick([fx.colors[0], fx.colors[1]]), alpha: 0.9, born: t, life: 0.45 })); }
                        if (high && fumes.length < 20 && Math.random() < 0.3) fumes.push(particle({ x: bb.x, y: bb.y, z: 0.2, vz: 0.6 + Math.random() * 0.6, vx: (Math.random() - 0.5) * 0.3, drag: 0.7, size: 2.5, color: fx.colors[1], alpha: 0.14, born: t, life: 1.2 }));
                    }
                }
                if (!high && t > 0.4 && fumes.length < 40 && Math.random() < 0.6) fumes.push(particle({ x: (Math.random() - 0.5) * r * 1.4, y: (Math.random() - 0.5) * r * 1.4, z: 0.2, vz: 1.4 + Math.random(), drag: 0.7, size: 3, color: '#e9f5e0', alpha: 0.3, born: t, life: 1.1 }));
                run(g, P, fumes, t, dt, 'smoke');
                run(g, P, drops, t, dt, 'drop');
            };
        },

        // A ritual: the magic circle is drawn on the table round the die, a star inside it, runes orbiting, a shaft of
        // light rising. A 1: the circle is half drawn, flickers and shatters into small curved pieces that fly off
        arcane({ g, P, fx, high }) {
            const frags = [];
            let broke = false;
            const runeRing = (r, z, rot, n, k, a) => {
                for (let i = 0; i < n; i++) {
                    const ang = i / n * TAU + rot, cx = Math.cos(ang) * r, cy = Math.sin(ang) * r;
                    line3(g, P, glyph(i + n, cx, cy, 0.2 * k).map(turn(0)).map(([x, y]) => [x, y, z]), 1.4, rgba(fx.colors[0], a), fx.colors[2]);
                }
            };
            return (t, dt) => {
                g.globalCompositeOperation = 'lighter';
                if (high) {
                    const fade = 1 - clamp01((t - 2.2) / 0.7), k = ease(clamp01(t / 0.6));
                    pool(g, P, 0, 0, 4.4, rgba(fx.colors[2], 0.3 * fade), rgba(fx.colors[2], 0));
                    // The ground circle, drawn round as it appears
                    const drawn = circle(3.7, 64).slice(0, Math.max(2, Math.round(65 * k)));
                    line3(g, P, drawn.map(turn(t * 0.5)).map(([x, y]) => [x, y, 0]), 2.4, rgba(fx.colors[0], 0.9 * fade), fx.colors[2]);
                    line3(g, P, circle(3.1, 64).map(turn(t * 0.5)).map(([x, y]) => [x, y, 0]), 1.4, rgba(fx.colors[1], 0.8 * fade * k), fx.colors[2]);
                    const star = Array.from({ length: 6 }, (_, i) => { const a = (i * 2) / 5 * TAU - Math.PI / 2; return [Math.cos(a) * 3.0, Math.sin(a) * 3.0]; }).map(turn(t * 0.5));
                    line3(g, P, star.map(([x, y]) => [x, y, 0]), 1.6, rgba(fx.colors[0], 0.75 * fade * k), fx.colors[2]);
                    runeRing(3.4, 0, t * 0.5, 12, k, 0.85 * fade);
                    hole(g, P);
                    // A shaft of light out of the die
                    const beam = span(t, 0.9, 1.2, 1.7, 2.4);
                    for (let i = 0; i < 8 && beam > 0; i++) blob(g, P(0, 0, 1 + i * 0.7), 1.2 - i * 0.08, fx.colors[3], 0.18 * beam);
                } else {
                    const k = ease(clamp01(t / 0.45)) * 0.62;
                    const pts = circle(3.4, 64).slice(0, Math.max(2, Math.round(65 * k)));
                    const flick = t > 0.45 ? (Math.random() > 0.4 ? 1 : 0.2) : 1;
                    if (t < 0.75) line3(g, P, pts.map(([x, y]) => [x, y, 0]), 2.2, rgba(fx.colors[2], 0.85 * flick), fx.colors[2]);
                    if (t >= 0.75 && !broke) {
                        broke = true;
                        // Small curved pieces of the circle, each spinning on its own as it flies off
                        for (let i = 0; i + 2 < pts.length; i += 2) {
                            const a0 = Math.atan2(pts[i][1], pts[i][0]);
                            let da = Math.atan2(pts[i + 2][1], pts[i + 2][0]) - a0;
                            if (da > Math.PI) da -= TAU;
                            if (da < -Math.PI) da += TAU;
                            const am = a0 + da / 2, sp = 1.2 + Math.random() * 2.5;
                            frags.push(particle({ x: Math.cos(am) * 3.4, y: Math.sin(am) * 3.4, z: 0.1, vx: Math.cos(am) * sp, vy: Math.sin(am) * sp, vz: 2 + Math.random() * 3, g: -10, drag: 0.6, vs: (Math.random() - 0.5) * 6, color: fx.colors[2], born: t, life: 1.2, a0: -da / 2, a1: da / 2, am }));
                        }
                    }
                    for (let i = frags.length - 1; i >= 0; i--) {
                        const f = frags[i], life = (t - f.born) / f.life;
                        if (life >= 1) { frags.splice(i, 1); continue; }
                        step(f, dt);
                        const c = Math.cos(f.spin), sn = Math.sin(f.spin);
                        const arc = Array.from({ length: 5 }, (_, k) => {
                            const a = f.am + f.a0 + (f.a1 - f.a0) * k / 4, lx = Math.cos(a) * 3.4 - Math.cos(f.am) * 3.4, ly = Math.sin(a) * 3.4 - Math.sin(f.am) * 3.4;
                            return [f.x + lx * c - ly * sn, f.y + lx * sn + ly * c, f.z];
                        });
                        line3(g, P, arc, 2, rgba(fx.colors[2], 0.9 * (1 - life)), fx.colors[2]);
                    }
                }
            };
        },

        // Dawn breaks on the die: rays of gold turn round it, two rings of light run over the table, motes of light
        // rise. A 1: the dawn starts, falters and flickers, the rays draw back and the light goes out
        dawn({ g, P, fx, high }) {
            const rays = Array.from({ length: 18 }, (_, i) => ({ a: i / 18 * TAU, l: i % 2 ? 0.6 : 1, w: i % 2 ? 0.06 : 0.1 }));
            const motes = [];
            return (t, dt) => {
                const o = P(0, 0, 1.2), u = fxUnit * o.k;
                g.globalCompositeOperation = 'lighter';
                if (high) {
                    const k = span(t, 0, 0.4, 2.0, 2.8), rise = ease(clamp01(t / 0.7));
                    pool(g, P, 0, 0, 4.6 * rise + 0.5, rgba(fx.colors[2], 0.32 * k), rgba(fx.colors[3], 0));
                    for (const r of rays) {
                        const a = r.a + t * 0.22, len = (1.4 + 3.4 * r.l * rise) * u;
                        const grad = g.createLinearGradient(o.x, o.y, o.x + Math.cos(a) * len, o.y + Math.sin(a) * len);
                        grad.addColorStop(0, rgba(fx.colors[1], 0.5 * k));
                        grad.addColorStop(1, rgba(fx.colors[2], 0));
                        g.fillStyle = grad;
                        g.beginPath();
                        g.moveTo(o.x + Math.cos(a - r.w) * u, o.y + Math.sin(a - r.w) * u);
                        g.lineTo(o.x + Math.cos(a) * len, o.y + Math.sin(a) * len);
                        g.lineTo(o.x + Math.cos(a + r.w) * u, o.y + Math.sin(a + r.w) * u);
                        g.closePath();
                        g.fill();
                    }
                    for (const [from, reach] of [[0.15, 4.4], [0.6, 5.6]]) {
                        const v = clamp01((t - from) / 0.9);
                        if (v > 0 && v < 1) line3(g, P, circle(1 + ease(v) * reach).map(([x, y]) => [x, y, 0]), 3 * (1 - v) + 0.6, rgba(fx.colors[1], 0.8 * (1 - v)), fx.colors[2]);
                    }
                    hole(g, P);
                    if (t < 2 && Math.random() < 0.8) {
                        const a = Math.random() * TAU, d = 1.2 + Math.random() * 3;
                        motes.push(particle({ x: Math.cos(a) * d, y: Math.sin(a) * d, z: 0.2, vz: 1 + Math.random() * 1.5, drag: 0.9, size: 1.2 + Math.random(), color: pick(fx.colors), born: t, life: 1.3 }));
                    }
                    run(g, P, motes, t, dt, 'dot');
                } else {
                    // A 1: the dawn starts as on a 20, then falters: it flickers, the rays draw back, the light goes out
                    // and the table darkens round the die
                    const rise = ease(clamp01(t / 0.55)) * (1 - ease(clamp01((t - 0.75) / 0.6)));
                    const flick = t > 0.5 && t < 0.95 ? (Math.random() > 0.35 ? 1 : 0.2) : 1;
                    const k = rise * flick;
                    if (k > 0.01) {
                        pool(g, P, 0, 0, 4.2 * rise + 0.5, rgba(fx.colors[2], 0.3 * k), rgba(fx.colors[3], 0));
                        for (const r of rays) {
                            const a = r.a + t * 0.22, len = (1.4 + 3 * r.l * rise) * u;
                            const grad = g.createLinearGradient(o.x, o.y, o.x + Math.cos(a) * len, o.y + Math.sin(a) * len);
                            grad.addColorStop(0, rgba(fx.colors[1], 0.5 * k));
                            grad.addColorStop(1, rgba(fx.colors[2], 0));
                            g.fillStyle = grad;
                            g.beginPath();
                            g.moveTo(o.x + Math.cos(a - r.w) * u, o.y + Math.sin(a - r.w) * u);
                            g.lineTo(o.x + Math.cos(a) * len, o.y + Math.sin(a) * len);
                            g.lineTo(o.x + Math.cos(a + r.w) * u, o.y + Math.sin(a + r.w) * u);
                            g.closePath();
                            g.fill();
                        }
                    }
                    const dark = ease(clamp01((t - 0.7) / 0.7)) * (1 - clamp01((t - 1.7) / 0.5));
                    if (dark > 0) {
                        g.globalCompositeOperation = 'source-over';
                        pool(g, P, 0, 0, 4.4, `rgba(8,5,2,${(0.7 * dark).toFixed(3)})`, 'rgba(8,5,2,0)');
                    }
                }
            };
        },

        // A heartbeat: rings of dark blood throb out over the table, a crimson mist turns round the die and drops of blood
        // are drawn up off the table, circle it and fall back. A 1: the blood pools under the die, darkens and dries
        // into a cracked crust
        blood({ g, P, fx, high }) {
            const drops = [];
            const mist = Array.from({ length: 12 }, () => ({ a: Math.random() * TAU, d: 1 + Math.random() * 2.5, s: 1 + Math.random(), ph: Math.random() * TAU }));
            // Spatter: drops thrown out from under the die, the farther ones smaller and drawn out the way they flew,
            // each with a tiny drop beyond it
            const splash = high ? [] : Array.from({ length: 26 }, () => { const a = Math.random() * TAU, d = 1.15 + Math.pow(Math.random(), 0.8) * 2.4; return { x: Math.cos(a) * d, y: Math.sin(a) * d, r: Math.max(0.05, 0.26 - d * 0.055 + Math.random() * 0.06), odd: Math.random() < 0.45, lobes: 3 + Math.floor(Math.random() * 3), ph: Math.random() * TAU, bits: Math.random() < 0.4 ? Array.from({ length: 1 + Math.floor(Math.random() * 2) }, () => ({ a: Math.random() * TAU, d: 1.6 + Math.random(), r: 0.25 + Math.random() * 0.2 })) : [], at: 0.03 + (d - 1.1) * 0.04 }; });
            const clots = high ? [] : Array.from({ length: 8 }, (_, i) => { const a = i / 7 * TAU + Math.random() * 0.5, d = i === 0 ? 0 : 1 + Math.random() * 0.8; return { x: Math.cos(a) * d, y: Math.sin(a) * d, dx: Math.cos(a), dy: Math.sin(a), r: i === 0 ? 1.4 : 0.8 + Math.random() * 0.5, ph: Math.random() * TAU }; });
            const clotShape = (c, cx, cy, r) => Array.from({ length: 25 }, (_, i) => { const a = i / 24 * TAU, k = 1 + 0.08 * Math.sin(3 * a + c.ph) + 0.05 * Math.sin(5 * a + 2 * c.ph); return [cx + Math.cos(a) * r * k, cy + Math.sin(a) * r * k]; });
            let raised = false;
            return (t, dt) => {
                const fade = 1 - clamp01((t - (high ? 2.3 : 1.8)) / 0.6);
                if (high) {
                    g.globalCompositeOperation = 'source-over';
                    for (const beat of [0.08, 0.36, 1.1, 1.38]) {
                        const v = clamp01((t - beat) / 0.75);
                        if (v <= 0 || v >= 1) continue;
                        line3(g, P, circle(1.1 + ease(v) * 4, 64).map(([x, y]) => [x, y, 0]), 7 * (1 - v) + 1, `rgba(120,6,24,${(0.55 * (1 - v) * fade).toFixed(3)})`);
                    }
                    g.globalCompositeOperation = 'screen';
                    pool(g, P, 0, 0, 3.2, rgba(fx.colors[1], 0.16 * fade), rgba(fx.colors[2], 0));
                    for (const m of mist) {
                        const q = P(Math.cos(m.a + t * 0.4) * m.d, Math.sin(m.a + t * 0.4) * m.d, 0.3);
                        stamp(g, q, m.s * fxUnit * q.k, fx.colors[2], 0.14 * fade * clamp01(t / 0.4) * (0.7 + 0.3 * Math.sin(t * 3 + m.ph)));
                    }
                    if (!raised && t > 0.15) {
                        raised = true;
                        for (let i = 0; i < 34; i++) drops.push({ a: Math.random() * TAU, r: 1.8 + Math.random() * 1.6, h: 1.2 + Math.random() * 1.6, sp: 1.2 + Math.random(), s: 1.6 + Math.random() * 1.6, at: Math.random() * 0.4 });
                    }
                    g.globalCompositeOperation = 'source-over';
                    for (const d of drops) {
                        const u = t - 0.15 - d.at;
                        if (u < 0) continue;
                        const up = ease(clamp01(u / 0.6)), down = clamp01((u - 1.3) / 0.5), a = d.a + u * d.sp;
                        const q = P(Math.cos(a) * d.r * (1 - 0.3 * up), Math.sin(a) * d.r * (1 - 0.3 * up), d.h * up * (1 - down * down));
                        g.fillStyle = rgba('#a50d2e', 0.92 * fade);
                        g.beginPath(); g.arc(q.x, q.y, d.s * q.k, 0, TAU); g.fill();
                        g.fillStyle = rgba(fx.colors[0], 0.55 * fade);
                        g.beginPath(); g.arc(q.x - d.s * 0.3 * q.k, q.y - d.s * 0.3 * q.k, d.s * 0.35 * q.k, 0, TAU); g.fill();
                    }
                } else {
                    // A 1: only a spatter of blood round the die, small drops that darken as they dry
                    const dry = ease(clamp01((t - 0.6) / 0.9));
                    g.globalCompositeOperation = 'source-over';
                    for (const d of splash) {
                        const k = ease(clamp01((t - d.at) / 0.1));
                        if (k <= 0) continue;
                        const q = P(d.x, d.y, 0), r = d.r * k * fxUnit * q.k;
                        g.fillStyle = rgba(mixHex('#8a0a22', '#2e0a05', dry), 0.92 * fade);
                        g.beginPath();
                        if (d.odd) {
                            // An irregular splotch: a round drop with a few soft lobes
                            for (let i = 0; i <= 28; i++) { const a = i / 28 * TAU, rr = r * (1 + 0.28 * Math.max(0, Math.sin(a * d.lobes + d.ph)) ** 2 - 0.08 * Math.sin(a * 2 + d.ph)); i ? g.lineTo(q.x + Math.cos(a) * rr, q.y + Math.sin(a) * rr) : g.moveTo(q.x + Math.cos(a) * rr, q.y + Math.sin(a) * rr); }
                            g.closePath();
                        } else g.arc(q.x, q.y, r, 0, TAU);
                        g.fill();
                        // Tiny round drops beside it
                        for (const b of d.bits) { g.beginPath(); g.arc(q.x + Math.cos(b.a) * r * b.d, q.y + Math.sin(b.a) * r * b.d, r * b.r, 0, TAU); g.fill(); }
                        // A wet glint while it is fresh
                        g.fillStyle = rgba('#ff8a9a', 0.45 * (1 - dry) * fade);
                        g.beginPath(); g.arc(q.x - r * 0.3, q.y - r * 0.3, r * 0.3, 0, TAU); g.fill();
                    }
                }
            };
        },

        // Clockwork: brass gears rise out of the table round the die, meshed, turning against each other, steam hissing
        // from them and sparks where the teeth meet. A 1: they start, grind, jam and one is thrown off in a puff of
        // black smoke
        gear({ g, P, fx, high }) {
            const all = [{ x: 0, y: 0, R: 1.6, n: 14, dir: 1, at: 0.05 }, { x: 2.75, y: 0.55, R: 1.05, n: 9, dir: -1, at: 0.22 }, { x: -2.05, y: -1.85, R: 1.2, n: 10, dir: -1, at: 0.36 }, { x: -0.75, y: 2.65, R: 0.85, n: 8, dir: -1, at: 0.5 }];
            // A 1 is smaller: three gears, closer in
            const gears = high ? all : all.slice(0, 3).map(gr => ({ ...gr, x: gr.x * 0.72, y: gr.y * 0.72, R: gr.R * 0.72 }));
            const puffs = [], sparks = [];
            let popped = null;
            const shape = (gr, cx, cy, rot, s) => {
                const pts = [], R = gr.R * s, d = 0.22 * s, w = TAU / gr.n;
                for (let i = 0; i < gr.n; i++) {
                    const a = rot + i * w;
                    pts.push([Math.cos(a - w * 0.32) * R, Math.sin(a - w * 0.32) * R], [Math.cos(a - w * 0.18) * (R + d), Math.sin(a - w * 0.18) * (R + d)], [Math.cos(a + w * 0.18) * (R + d), Math.sin(a + w * 0.18) * (R + d)], [Math.cos(a + w * 0.32) * R, Math.sin(a + w * 0.32) * R]);
                }
                return pts.map(([x, y]) => [x + cx, y + cy]);
            };
            return (t, dt) => {
                const fade = 1 - clamp01((t - (high ? 2.3 : 1.9)) / 0.6);
                g.globalCompositeOperation = 'source-over';
                for (const gr of gears) {
                    const s = ease(clamp01((t - gr.at) / 0.35));
                    if (s <= 0) continue;
                    let spin = high ? t * 1.4 * gr.dir * (1.6 / gr.R) : Math.min(t, 0.7) * 1.1 * gr.dir * (1.6 / gr.R) + (t > 0.7 && t < 1.15 ? Math.sin(t * 70) * 0.035 : 0);
                    let cx = gr.x, cy = gr.y, z = 0.02, alpha = 1;
                    if (!high && gr === gears[1] && t > 1.15) {
                        if (!popped) {
                            popped = { z: 0, vz: 3.5 };
                            for (let i = 0; i < 7; i++) puffs.push(particle({ x: gr.x, y: gr.y, z: 0.3, vx: (Math.random() - 0.5) * 0.8, vy: (Math.random() - 0.5) * 0.8, vz: 0.6 + Math.random() * 0.6, drag: 0.6, size: 3 + Math.random() * 3, color: pick(['#3d3733', '#56504b']), alpha: 0.45, born: t, life: 1.2 }));
                        }
                        const u = t - 1.15;
                        popped.vz -= 18 * dt;
                        popped.z = Math.max(0, popped.z + popped.vz * dt);
                        cx += 1.6 * u; cy += 0.6 * u; z = popped.z; spin += u * 8;
                        alpha = 1 - clamp01((t - 1.6) / 0.4);
                    }
                    const c = P(cx, cy, z), Rpx = gr.R * s * fxUnit * c.k;
                    const grad = g.createRadialGradient(c.x - Rpx * 0.3, c.y - Rpx * 0.3, Rpx * 0.1, c.x, c.y, Rpx * 1.25);
                    grad.addColorStop(0, '#f6d68a');
                    grad.addColorStop(0.6, '#c08a32');
                    grad.addColorStop(1, '#6b4a1f');
                    g.globalAlpha = Math.max(0, Math.min(1, fade * alpha));
                    path(g, onTable(P, shape(gr, cx, cy, spin, s), z), true);
                    g.fillStyle = grad; g.fill();
                    g.strokeStyle = 'rgba(40,25,8,0.85)'; g.lineWidth = 1.2; g.stroke();
                    // The hub and the holes between the spokes
                    g.fillStyle = 'rgba(30,18,6,0.9)';
                    g.beginPath(); g.arc(c.x, c.y, Rpx * 0.2, 0, TAU); g.fill();
                    for (let k = 0; k < 5; k++) {
                        const a = spin + k / 5 * TAU, h = P(cx + Math.cos(a) * gr.R * 0.55 * s, cy + Math.sin(a) * gr.R * 0.55 * s, z);
                        g.beginPath(); g.arc(h.x, h.y, Rpx * 0.14, 0, TAU); g.fill();
                    }
                    g.globalAlpha = 1;
                }
                if (high && t > 0.5 && t < 2 && Math.random() < 0.5) {
                    const gr = pick(gears.slice(1)), a = Math.atan2(-gr.y, -gr.x), mx = gr.x + Math.cos(a) * gr.R, my = gr.y + Math.sin(a) * gr.R;
                    sparks.push(particle({ x: mx, y: my, z: 0.1, vx: (Math.random() - 0.5) * 3, vy: (Math.random() - 0.5) * 3, vz: 1.5 + Math.random() * 2, g: -10, drag: 0.5, size: 1, color: pick(['#ffe9a0', '#ffc247']), born: t, life: 0.4 }));
                    if (Math.random() < 0.4) puffs.push(particle({ x: gr.x, y: gr.y, z: 0.2, vz: 1 + Math.random(), drag: 0.7, size: 3 + Math.random() * 3, color: '#efe9de', alpha: 0.3, born: t, life: 1.1 }));
                }
                g.globalCompositeOperation = 'source-over';
                run(g, P, puffs, t, dt, 'smoke');
                g.globalCompositeOperation = 'lighter';
                run(g, P, sparks, t, dt, 'dot');
            };
        },

        // The sands of time: a dial of twelve marks is drawn on the table round the die, its hand sweeps round twice and
        // sand is drawn up off the rim in a spiral round the die. A 1: a ring of sand drains into the die like the last
        // of an hourglass and the light dims
        sands({ g, P, fx, high }) {
            const grains = [], heap = [];
            const R = 3.2;
            const drain = high ? [] : Array.from({ length: 280 }, () => { const a = Math.random() * TAU, d = 1.3 + Math.sqrt(Math.random()) * 1.7; return { a, d, at: (d - 1.3) / 1.7 * 0.45 + Math.random() * 0.3, c: Math.random() < 0.6 ? 1 : 2 }; });
            return (t, dt) => {
                const fade = 1 - clamp01((t - (high ? 2.3 : 1.9)) / 0.6), k = ease(clamp01(t / 0.5));
                if (!high) {
                    // A 1: time runs out: a ring of sand lies round the die and drains into it, turning inward faster and
                    // faster like the last of an hourglass, and the light round it dims
                    g.globalCompositeOperation = 'source-over';
                    const left = 1 - ease(clamp01((t - 0.4) / 1.2));
                    pool(g, P, 0, 0, 1.2 + 2 * k * left, rgba(fx.colors[3], 0.35 * fade * k), rgba(fx.colors[3], 0));
                    const dark = ease(clamp01((t - 0.9) / 0.7)) * fade;
                    if (dark > 0) pool(g, P, 0, 0, 3.6, `rgba(10,8,4,${(0.45 * dark).toFixed(3)})`, 'rgba(10,8,4,0)');
                    g.globalCompositeOperation = 'lighter';
                    for (const gr of drain) {
                        const u = ease(clamp01((t - 0.35 - gr.at) / 0.9));
                        if (u >= 1) continue;
                        const r = lerp(gr.d, 1, u), a = gr.a + u * u * 3, q = P(Math.cos(a) * r, Math.sin(a) * r, 0.02);
                        g.fillStyle = rgba(fx.colors[gr.c], 0.85 * k * fade * (1 - u * u));
                        g.fillRect(q.x - 0.9, q.y - 0.9, 1.8, 1.8);
                    }
                    return;
                }
                const dim = 1;
                g.globalCompositeOperation = 'lighter';
                pool(g, P, 0, 0, R + 0.8, rgba(fx.colors[2], 0.14 * fade * dim), rgba(fx.colors[2], 0));
                line3(g, P, circle(R * k, 72).map(([x, y]) => [x, y, 0]), 2, rgba(fx.colors[1], 0.8 * fade * k * dim), fx.colors[2]);
                for (let i = 0; i < 12; i++) {
                    const a = i / 12 * TAU - Math.PI / 2, long = i % 3 === 0, r0 = (R - 0.35 - (long ? 0.25 : 0)) * k, r1 = (R - 0.1) * k;
                    line3(g, P, [[Math.cos(a) * r0, Math.sin(a) * r0, 0], [Math.cos(a) * r1, Math.sin(a) * r1, 0]], long ? 2.2 : 1.3, rgba(fx.colors[0], 0.85 * fade * k * dim));
                }
                const hand = high ? -Math.PI / 2 + ease(clamp01((t - 0.3) / 1.5)) * TAU * 2 : -Math.PI / 2 + ease(clamp01(t / 0.8)) * 1.3 + (t > 0.8 && t < 1.3 ? Math.sin(t * 45) * 0.05 : 0);
                line3(g, P, [[Math.cos(hand) * 1.15, Math.sin(hand) * 1.15, 0.02], [Math.cos(hand) * (R - 0.5), Math.sin(hand) * (R - 0.5), 0.02]], 3, rgba(fx.colors[0], 0.95 * fade * k), fx.colors[1]);
                if (high) {
                    if (t > 0.3 && t < 2) for (let i = 0; i < 9; i++) grains.push({ a: Math.random() * TAU, born: t, sp: 1.6 + Math.random() });
                    g.globalCompositeOperation = 'lighter';
                    for (let i = grains.length - 1; i >= 0; i--) {
                        const gr = grains[i], u = t - gr.born;
                        if (u > 1.2) { grains.splice(i, 1); continue; }
                        const a = gr.a + u * gr.sp * 2.2, r = lerp(R - 0.2, 1.25, ease(u / 1.2)), q = P(Math.cos(a) * r, Math.sin(a) * r, u * 1.5);
                        g.fillStyle = rgba(fx.colors[1], 0.85 * (1 - u / 1.2) * fade);
                        g.fillRect(q.x - 0.9, q.y - 0.9, 1.8, 1.8);
                    }
                }
            };
        },

        // The deep rises: a shower of rain falls round the die, each drop a streak that ends in a little ring where it
        // lands, and slow wide rings of water run out from the die. A 1: a whirlpool opens under the die and drains everything away
        tide({ g, P, fx, high }) {
            const rain = [], ripples = [], swirl = [];
            return (t, dt) => {
                g.globalCompositeOperation = 'lighter';
                if (high) {
                    const k = 1 - clamp01((t - 2.2) / 0.7);
                    pool(g, P, 0, 0, 5, rgba(fx.colors[2], 0.2 * k), rgba(fx.colors[2], 0));
                    for (let i = 0; i < 3; i++) {
                        const v = (t - 0.05 - i * 0.55) / 1.8;
                        if (v <= 0 || v >= 1) continue;
                        const R = 1 + ease(v) * 5;
                        line3(g, P, circle(R, 72).map(([x, y]) => [x, y, 0]), 2 * (1 - v) + 0.6, rgba(fx.colors[1], 0.7 * (1 - v) * k), fx.colors[2]);
                    }
                    hole(g, P);
                    // The rain: streaks falling, a ring where each lands
                    if (t < 2.2) {
                        if (Math.random() < 0.9) {
                            const a = Math.random() * TAU, d = 0.9 + Math.sqrt(Math.random()) * 4.6;
                            rain.push({ x: Math.cos(a) * d, y: Math.sin(a) * d, z: 2.5 + Math.random() * 2.5, v: 9 + Math.random() * 4 });
                        }
                    }
                    for (let i = rain.length - 1; i >= 0; i--) {
                        const d = rain[i];
                        d.z -= d.v * dt;
                        if (d.z <= 0) {
                            rain.splice(i, 1);
                            ripples.push({ x: d.x, y: d.y, born: t, s: 0.25 + Math.random() * 0.25 });
                            continue;
                        }
                        line3(g, P, [[d.x, d.y, d.z], [d.x, d.y, d.z + 0.35]], 1.2, rgba(fx.colors[0], 0.6 * k));
                    }
                    for (let i = ripples.length - 1; i >= 0; i--) {
                        const rp = ripples[i], u = (t - rp.born) / 0.7;
                        if (u >= 1) { ripples.splice(i, 1); continue; }
                        line3(g, P, circle(0.05 + ease(u) * rp.s, 20).map(([x, y]) => [x + rp.x, y + rp.y, 0]), 1.2, rgba(fx.colors[1], 0.75 * (1 - u) * k));
                        if (u < 0.5) line3(g, P, circle(0.02 + ease(u * 2) * rp.s * 0.45, 14).map(([x, y]) => [x + rp.x, y + rp.y, 0]), 1, rgba(fx.colors[0], 0.5 * (1 - u * 2) * k));
                    }
                } else {
                    const k = span(t, 0, 0.3, 1.5, 2.2);
                    g.globalCompositeOperation = 'source-over';
                    // A 1: a whirlpool opens under the die: the water darkens towards a deep middle, arms of foam wind in
                    // faster near the centre, rings of foam tighten, bubbles and flecks spiral down into it
                    pool(g, P, 0, 0, 2.7, `rgba(2,14,22,${(0.65 * k).toFixed(3)})`, 'rgba(2,14,22,0)');
                    pool(g, P, 0, 0, 1.4, `rgba(0,4,8,${(0.8 * k).toFixed(3)})`, 'rgba(0,4,8,0)');
                    g.globalCompositeOperation = 'lighter';
                    for (let arm = 0; arm < 6; arm++) {
                        const pts = Array.from({ length: 41 }, (_, s) => { const v = s / 40, r = 2.2 * (1 - v) + 0.95, a = arm / 6 * TAU + v * 4.6 + t * (2.2 + v * 2.5); return [Math.cos(a) * r, Math.sin(a) * r, 0]; });
                        line3(g, P, pts, 3, rgba(fx.colors[2], 0.22 * k));
                        line3(g, P, pts, 1.2, rgba(fx.colors[0], 0.55 * k), fx.colors[2]);
                    }
                    for (let i = 0; i < 3; i++) {
                        const v = (t * 0.7 + i / 3) % 1, R = 2.3 * (1 - v) + 1.05;
                        line3(g, P, circle(R, 48).map(([x, y]) => [x, y, 0]), 1, rgba(fx.colors[1], 0.5 * Math.sin(v * Math.PI) * k));
                    }
                    if (t < 1.5 && Math.random() < 0.7) swirl.push({ a: Math.random() * TAU, r: 2.3 + Math.random() * 0.6, s: 0.8 + Math.random() * 1.1 });
                    for (let i = swirl.length - 1; i >= 0; i--) {
                        const b = swirl[i];
                        b.r -= (0.6 + (3 - b.r) * 0.7) * dt;
                        b.a += (1.4 + 3.2 / Math.max(0.6, b.r)) * dt;
                        if (b.r < 1.05) { swirl.splice(i, 1); continue; }
                        drawParticle(g, P(Math.cos(b.a) * b.r, Math.sin(b.a) * b.r, 0.05), particle({ size: b.s * (0.4 + b.r / 3), color: fx.colors[0], alpha: 0.75 * k }), 'ring', 0);
                    }
                    hole(g, P);
                }
            };
        }
    };

    // ----- The voice of the critical moment of a special die: made here with the Web Audio API (no sound files) -----
    // A natural 20 rises and shines, a natural 1 falls and dies out. It follows the sound switch and the volume of the
    // dice, and lasts about as long as the effect.
    let critAudio = null;

    function critSound(skin, high, b) {
        // Without a throw (the preview in the settings) the volume of the dice box, or its default
        const volume = b ? b.volume : box ? box.volume : 60;
        if (!read().sound || (b && !b.sounds) || !(volume > 0)) return;
        const Ctx = window.AudioContext || window.webkitAudioContext;
        if (!Ctx) return;
        try {
            critAudio = critAudio || new Ctx();
            if (critAudio.state === 'suspended') critAudio.resume();
            const a = critAudio, t0 = a.currentTime + 0.02;
            const out = a.createGain();
            out.gain.value = 0.55 * Math.min(1, volume / 100);
            out.connect(a.destination);
            (critVoices[skin] || critVoices.ember)(voice(a, out, t0), high);
        } catch { }
    }

    // The pieces the voices are made of: a tone that glides, a filtered noise, a short run of notes
    function voice(a, out, t0) {
        let noiseBuffer = null;
        const env = (g, at, dur, peak, attack = 0.01) => {
            g.gain.setValueAtTime(0.0001, t0 + at);
            g.gain.exponentialRampToValueAtTime(peak, t0 + at + attack);
            g.gain.exponentialRampToValueAtTime(0.0001, t0 + at + dur);
        };
        const tone = (freq, at, dur, { to = freq, type = 'sine', peak = 0.3, attack = 0.01 } = {}) => {
            const o = a.createOscillator(), g = a.createGain();
            o.type = type;
            o.frequency.setValueAtTime(freq, t0 + at);
            o.frequency.exponentialRampToValueAtTime(Math.max(20, to), t0 + at + dur);
            env(g, at, dur, peak, attack);
            o.connect(g).connect(out);
            o.start(t0 + at);
            o.stop(t0 + at + dur + 0.05);
        };
        const noise = (at, dur, { from = 2000, to = from, filter = 'bandpass', q = 1, peak = 0.25, attack = 0.01 } = {}) => {
            if (!noiseBuffer) {
                noiseBuffer = a.createBuffer(1, a.sampleRate * 2, a.sampleRate);
                const d = noiseBuffer.getChannelData(0);
                for (let i = 0; i < d.length; i++) d[i] = Math.random() * 2 - 1;
            }
            const s = a.createBufferSource(), f = a.createBiquadFilter(), g = a.createGain();
            s.buffer = noiseBuffer;
            f.type = filter;
            f.Q.value = q;
            f.frequency.setValueAtTime(from, t0 + at);
            f.frequency.exponentialRampToValueAtTime(Math.max(20, to), t0 + at + dur);
            env(g, at, dur, peak, attack);
            s.connect(f).connect(g).connect(out);
            s.start(t0 + at);
            s.stop(t0 + at + dur + 0.05);
        };
        const notes = (list, step, dur, opts) => list.forEach((freq, i) => tone(freq, i * step, dur, opts));
        const crackle = (at, dur, count, peak = 0.2) => {
            for (let i = 0; i < count; i++) noise(at + Math.random() * dur, 0.03, { from: 1500 + Math.random() * 3000, q: 4, peak, attack: 0.002 });
        };
        return { tone, noise, notes, crackle };
    }

    const critVoices = {
        ember: (v, high) => high
            ? (v.noise(0, 0.9, { from: 300, to: 2400, filter: 'lowpass', peak: 0.35, attack: 0.08 }), v.crackle(0.1, 1.4, 18), v.tone(110, 0, 1.2, { to: 220, type: 'sawtooth', peak: 0.06 }))
            : (v.noise(0, 1.2, { from: 1800, to: 200, filter: 'lowpass', peak: 0.3 }), v.crackle(0.2, 0.8, 7, 0.12), v.noise(0.9, 0.5, { from: 4000, to: 6000, filter: 'highpass', peak: 0.08 })),
        stardust: (v, high) => high
            ? v.notes([1047, 1319, 1568, 2093, 2637], 0.09, 0.9, { type: 'triangle', peak: 0.16 })
            : v.notes([1568, 1319, 1047, 784, 523], 0.14, 0.8, { type: 'triangle', peak: 0.12 }),
        frost: (v, high) => high
            ? (v.notes([2349, 3136, 2637, 3520], 0.07, 0.6, { type: 'sine', peak: 0.12 }), v.noise(0, 0.4, { from: 6000, filter: 'highpass', peak: 0.08 }))
            : (v.noise(0, 0.08, { from: 3000, q: 2, peak: 0.35, attack: 0.002 }), v.noise(0.12, 0.25, { from: 2200, to: 800, q: 2, peak: 0.2, attack: 0.002 }), v.tone(600, 0.1, 0.8, { to: 300, type: 'triangle', peak: 0.06 })),
        storm: (v, high) => high
            ? (v.noise(0, 0.12, { from: 5000, filter: 'highpass', peak: 0.5, attack: 0.002 }), v.noise(0.1, 1.8, { from: 400, to: 60, filter: 'lowpass', peak: 0.45, attack: 0.05 }))
            : v.noise(0.15, 1.8, { from: 180, to: 50, filter: 'lowpass', peak: 0.35, attack: 0.4 }),
        bone: (v, high) => high
            ? (v.tone(330, 0, 1.6, { to: 660, type: 'sine', peak: 0.12, attack: 0.3 }), v.noise(0, 1.4, { from: 800, to: 2400, q: 6, peak: 0.12, attack: 0.3 }))
            : (v.tone(220, 0, 1.8, { to: 110, type: 'sine', peak: 0.14, attack: 0.3 }), v.tone(233, 0, 1.8, { to: 104, type: 'sine', peak: 0.08, attack: 0.3 })),
        hoard: (v, high) => high
            ? Array.from({ length: 14 }, (_, i) => v.tone(2600 + Math.random() * 1600, 0.05 + i * 0.07 + Math.random() * 0.04, 0.25, { type: 'triangle', peak: 0.1, attack: 0.002 }))
            : [0, 0.25, 0.45, 0.6, 0.7].forEach((at, i) => v.tone(3200 - i * 300, at, 0.2, { type: 'triangle', peak: 0.12 - i * 0.015, attack: 0.002 })),
        abyss: (v, high) => high
            ? (v.tone(40, 0, 1.8, { to: 90, type: 'sine', peak: 0.4, attack: 0.2 }), v.noise(0, 1.5, { from: 2000, to: 150, filter: 'lowpass', peak: 0.2, attack: 0.3 }))
            : (v.tone(70, 0, 2, { to: 30, type: 'sine', peak: 0.45, attack: 0.05 }), v.noise(0, 1.6, { from: 300, to: 40, filter: 'lowpass', peak: 0.25 })),
        fey: (v, high) => high
            ? (v.notes([1760, 2217, 2637, 3520, 2637, 3520], 0.06, 0.4, { type: 'sine', peak: 0.1 }), v.noise(0, 0.6, { from: 7000, filter: 'highpass', peak: 0.05 }))
            : v.notes([1760, 1661, 1480, 1245], 0.15, 0.5, { type: 'sine', peak: 0.09 }),
        acid: (v, high) => high
            ? (Array.from({ length: 12 }, (_, i) => v.tone(400 + Math.random() * 300, i * 0.08, 0.08, { to: 900 + Math.random() * 400, type: 'sine', peak: 0.12, attack: 0.005 })), v.noise(0.1, 1.1, { from: 5000, filter: 'highpass', peak: 0.07 }))
            : Array.from({ length: 8 }, (_, i) => v.tone(220 + Math.random() * 80, i * 0.16, 0.14, { to: 120, type: 'sine', peak: 0.16, attack: 0.01 })),
        arcane: (v, high) => high
            ? [523, 659, 784, 1047].forEach(freq => v.tone(freq, 0, 1.8, { type: 'sine', peak: 0.08, attack: 0.15 }))
            : [494, 523, 740].forEach(freq => v.tone(freq, 0, 1.2, { to: freq * 0.85, type: 'sawtooth', peak: 0.04, attack: 0.05 })),
        dawn: (v, high) => high
            ? [392, 494, 587, 784].forEach((freq, i) => v.tone(freq, i * 0.12, 1.8 - i * 0.12, { type: 'triangle', peak: 0.08, attack: 0.25 }))
            : v.tone(587, 0, 1.8, { to: 294, type: 'triangle', peak: 0.12, attack: 0.1 }),
        blood: (v, high) => {
            const beats = high ? [0, 0.42, 0.74, 0.98, 1.16, 1.3] : [0, 0.4, 0.85, 1.4];
            beats.forEach((at, i) => {
                const k = high ? 1 : 1 - i * 0.22;
                v.tone(70, at, 0.18, { to: 45, type: 'sine', peak: 0.5 * k, attack: 0.005 });
                v.tone(60, at + 0.14, 0.16, { to: 40, type: 'sine', peak: 0.3 * k, attack: 0.005 });
            });
        },
        gear: (v, high) => high
            ? (Array.from({ length: 8 }, (_, i) => v.noise(i * 0.09, 0.03, { from: 2500, q: 6, peak: 0.3, attack: 0.002 })), v.tone(90, 0.3, 1.1, { to: 140, type: 'square', peak: 0.04, attack: 0.1 }))
            : (Array.from({ length: 5 }, (_, i) => v.noise(i * (0.12 + i * 0.05), 0.04, { from: 1800, q: 6, peak: 0.3, attack: 0.002 })), v.noise(0.95, 0.15, { from: 400, q: 2, peak: 0.35, attack: 0.002 })),
        sands: (v, high) => high
            ? (v.noise(0, 1.3, { from: 2500, to: 5000, q: 0.7, peak: 0.12, attack: 0.3 }), v.tone(1568, 0.6, 1, { type: 'sine', peak: 0.1 }))
            : v.noise(0, 1.8, { from: 3500, to: 600, q: 0.7, peak: 0.14, attack: 0.05 }),
        tide: (v, high) => high
            ? (v.noise(0, 1.1, { from: 300, to: 3000, filter: 'lowpass', peak: 0.3, attack: 0.6 }), v.noise(1.0, 0.8, { from: 3000, to: 500, filter: 'lowpass', peak: 0.35, attack: 0.02 }))
            : v.noise(0, 2, { from: 1500, to: 200, filter: 'lowpass', peak: 0.25, attack: 0.1 })
    };

    // A natural 20 (high) or 1 of a special die; with the box and the die it is played where the die rests
    function critical(fx, high, b, die, skin) {
        const c = fxLayer(), g = c.getContext('2d');
        const dpr = Math.min(2, window.devicePixelRatio || 1);
        c.width = Math.round(innerWidth * dpr);
        c.height = Math.round(innerHeight * dpr);
        c.classList.add('shown');
        const { P, px } = space(b, die);
        fxUnit = px;
        fxDie = !!(b && die);
        const make = effects[skin] || effects.ember;
        const frameOf = make({ g, P, px, fx, high });
        const duration = high ? 3 : 2.3;
        const start = performance.now();
        let last = start;
        return new Promise((done) => {
            const frame = () => {
                const now = performance.now();
                const t = (now - start) / 1000, dt = Math.min(0.05, Math.max(0, (now - last) / 1000));
                last = now;
                // The die flares with the colour of the effect, or dims on a 1 (the pulse of its texture multiplies it)
                critFlare = high ? Math.max(0, 1 - t / 1.4) * 3 : -Math.min(0.8, Math.sin(Math.min(1, t / 1.2) * Math.PI) * 0.8);
                g.setTransform(dpr, 0, 0, dpr, 0, 0);
                g.clearRect(0, 0, innerWidth, innerHeight);
                g.globalAlpha = 1;
                // The first light (or shadow) on the table, under every effect
                try {
                    if (high) {
                        g.globalCompositeOperation = 'lighter';
                        const fl = Math.max(0, 1 - t / 0.7);
                        // (the fire has its own, gentler, start)
                        if (fl > 0.01) pool(g, P, 0, 0, 2 + ease(t / 0.7) * 4, rgba(fx.colors[0], (skin === 'ember' ? 0.2 : 0.7) * fl), rgba(fx.colors[1], 0));
                    }
                    frameOf(t, dt);
                    // The die stays in front of its effect (whatever was drawn where it rests is cleared), except the
                    // storm's lightning and the hoard's coins, which come down on it
                    if (skin !== 'storm' && skin !== 'hoard') hole(g, P);
                } catch { }
                g.globalCompositeOperation = 'source-over';
                g.globalAlpha = 1;
                if (t < duration) {
                    requestAnimationFrame(frame);
                } else {
                    critFlare = 0;
                    g.setTransform(1, 0, 0, 1, 0, 0);
                    g.clearRect(0, 0, c.width, c.height);
                    c.classList.remove('shown');
                    done();
                }
            };
            requestAnimationFrame(frame);
        });
    }

    // The d20s of a throw, on the screen, with their natural result: the dice of the library in the order thrown
    function d20s(b, thrown) {
        const list = (b.diceList || []).filter(d => (d.shape || d.notation?.type || '') === 'd20');
        const faces = thrown.filter(d => d.sides === 20);
        return faces.map((f, i) => ({ face: f, die: list[i] || null }));
    }

    // The dice fade away a while after they rest. A throw that starts meanwhile cancels both steps: before, the fading
    // of the previous throw could still empty the box under the new dice, which vanished in the middle of their roll
    function hideLater(ms) {
        keepShown();
        hideTimer = setTimeout(() => {
            if (!layer) return;
            layer.classList.add('fading');
            stopPulse();
            fadeTimer = setTimeout(() => {
                layer.classList.remove('shown', 'fading');
                try { box && box.clearDice(); } catch { }
            }, 350);
        }, ms);
    }

    function keepShown() {
        clearTimeout(hideTimer);
        clearTimeout(fadeTimer);
        hideTimer = fadeTimer = null;
    }

    async function throwDice(dice, colorOverride) {
        const s = read();
        // The dice of another player are resin in their colour
        const skin = colorOverride ? 'resin' : s.skin;
        keepShown();
        const b = await ensureBox(s.sound);
        await applyLook(b, skin, colorOverride || s.color);
        layer.classList.remove('fading');
        layer.classList.add('shown');
        layer.dataset.skin = skin;
        try { b.clearDice(); } catch { }
        const special = specials[skin];
        const { text, thrown } = notation(dice);
        // The physics settles in one or two seconds; never wait longer than ten (a slow device painting new dice)
        const rolled = b.roll(text);
        if (special) startPulse(b, special);
        await Promise.race([rolled, new Promise(r => setTimeout(r, 10000))]);
        // A natural 20 or 1 of a d20 that counts (not the one set aside by advantage or disadvantage)
        const natural = d20s(b, thrown).filter(x => !x.face.dropped && (x.face.value === 20 || x.face.value === 1));
        // Every die: rings on the felt around a natural 20 (gold) or 1 (red)
        for (const x of natural) if (x.die) ring(b, x.die, x.face.value === 20);
        const crits = special ? natural : [];
        if (!special && natural.length > 0) {
            hideLater(2200);
            return true;
        }
        if (crits.length > 0) {
            const shown = crits.find(x => x.face.value === 20) || crits[0];
            hideLater(3300);
            critSound(skin, shown.face.value === 20, b);
            await critical(special.fx, shown.face.value === 20, b, shown.die, skin);
            return true;
        }
        hideLater(1100);
        return true;
    }

    // The look chosen made ready before it is thrown: the box, the colours or the texture of the special die, and the
    // faces of every kind of die painted once (the slow part on the first throw of a new look). Queued with the throws,
    // so a throw asked meanwhile waits for it instead of starting half ready
    function ready() {
        const s = read();
        if (!s.enabled || !available()) return Promise.resolve(false);
        const run = queue.then(async () => {
            const b = await ensureBox(s.sound);
            await applyLook(b, s.skin, s.color);
            const f = b.DiceFactory;
            for (const type of ['d4', 'd6', 'd8', 'd10', 'd12', 'd20', 'd100']) {
                try { f.create(type); } catch { }
            }
            await new Promise(r => setTimeout(r, 0));
            return true;
        }).catch(() => false);
        queue = run.then(() => { }, () => { });
        return run;
    }

    // Prepares the box while the page is idle: the library, the scene and the sounds are ready before the first roll
    function prepare() {
        const s = read();
        if (!s.enabled || !available()) return Promise.resolve(false);
        return ensureBox(s.sound).then(() => true, () => false);
    }

    function idle(fn) {
        if ('requestIdleCallback' in window) requestIdleCallback(fn, { timeout: 6000 });
        else setTimeout(fn, 2500);
    }

    // While the page is idle: the box, then the look chosen (the first throw does not paint the dice)
    const warm = () => prepare().then(ok => ok && ready());
    if (document.readyState === 'complete') idle(warm);
    else window.addEventListener('load', () => setTimeout(() => idle(warm), 1500), { once: true });

    return {
        // The settings of this device: { enabled, skin, color (a palette name or "#rrggbb"), sound, others }
        settings: () => read(),
        save(s) {
            let now = {};
            try { now = JSON.parse(localStorage.getItem(key) || '{}') || {}; } catch { now = {}; }
            const next = { ...now, ...(s || {}) };
            try { localStorage.setItem(key, JSON.stringify(next)); } catch { }
            return read();
        },
        colors: () => Object.keys(colors),
        skins: () => ['resin', ...Object.keys(specials)],
        // The effect of a natural 20 (or 1) of a special die, in the middle of the screen: to see it in the settings
        critical(skin, high) {
            const special = specials[skin];
            if (!special || !available()) return Promise.resolve(false);
            critSound(skin, high !== false, null);
            return critical(special.fx, high !== false, null, null, skin).then(() => true);
        },
        // The special dice the account has unlocked (from the server)
        unlocked(list) {
            unlocked = new Set((list || []).filter(x => specials[x]));
            return read();
        },
        available,
        prepare,
        ready,

        // Throws the dice of a roll already decided ([{ sides, value }]) and resolves when they rest: true when they
        // were shown, false when the flat animation is to be used (switched off, no WebGL, a die it cannot draw).
        // Rolls arriving together are thrown one after the other.
        roll(dice, options) {
            const s = read();
            const list = (dice || []).filter(d => d && sides.has(d.sides));
            if (!s.enabled || !available() || list.length === 0 || list.length !== (dice || []).length || list.length > 20) {
                return Promise.resolve(false);
            }
            if (options && options.remote && !s.others) return Promise.resolve(false);
            const run = queue.then(() => throwDice(list, options && options.color)).catch(() => false);
            queue = run.then(() => { }, () => { });
            return run;
        },

        clear() {
            keepShown();
            if (layer) layer.classList.remove('shown', 'fading');
            try { box && box.clearDice(); } catch { }
        }
    };
})();
