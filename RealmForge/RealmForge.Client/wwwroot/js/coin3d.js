// RealmForge coin: a gold coin tossed in the middle of the screen, seen from above, for the risks the app rolls (the wand
// that may crumble with its last charge, the horn that may explode). The result is never decided here: the app rolls a
// die and the coin shows what it means. One side is whole, the other is the same side broken; on the lucky result of
// some items the whole side lights up. Drawn with the three.js of the 3D dice, prepared the first time it is needed;
// it follows their settings (on or off, sound, the rolls of the others) and their limits (WebGL, reduced motion).
window.rfCoin = (() => {
    const SIZE = 1024, C = SIZE / 2;
    const SRGB = 3001, ACES = 4, EQUIRECT = 303, SOFT_SHADOWS = 2, BOTH_SIDES = 2;
    const REST = 0.08;

    let stage = null, loading = null, queue = Promise.resolve(), hideTimer = null, fadeTimer = null;

    // ----- The two sides, drawn as heights: white stands out, black is cut in -----

    const canvas = (w = SIZE, h = w) => { const c = document.createElement('canvas'); c.width = w; c.height = h; return c; };

    function whole(g) {
        g.lineWidth = 10;
        g.beginPath(); g.arc(C, C, 455, 0, 7); g.stroke();
        for (let i = 0; i < 60; i++) {
            const a = i * Math.PI / 30;
            g.beginPath(); g.arc(C + Math.cos(a) * 422, C + Math.sin(a) * 422, 7, 0, 7); g.fill();
        }
        symbol(g);
    }

    function symbol(g) {
        g.lineWidth = 40;
        g.lineCap = 'round';
        g.beginPath(); g.arc(C, C, 185, 0, 7); g.stroke();
        g.beginPath(); g.arc(C, C, 54, 0, 7); g.fill();
        for (let i = 0; i < 4; i++) {
            const a = i * Math.PI / 2;
            g.beginPath(); g.moveTo(C + Math.cos(a) * 255, C + Math.sin(a) * 255); g.lineTo(C + Math.cos(a) * 345, C + Math.sin(a) * 345); g.stroke();
        }
    }

    // Four cracks run from the middle to the rim, each with a branch
    const cracks = [
        [[512, 512], [560, 430], [530, 360], [610, 270], [590, 190], [640, 90]],
        [[512, 512], [610, 540], [680, 500], [770, 560], [850, 540], [935, 600]],
        [[512, 512], [480, 610], [530, 690], [450, 780], [470, 860], [420, 945]],
        [[512, 512], [410, 500], [350, 430], [260, 440], [190, 370], [85, 390]],
        [[610, 270], [700, 250], [760, 180]], [[770, 560], [800, 650], [870, 700]],
        [[450, 780], [350, 790], [290, 860]], [[350, 430], [340, 330], [270, 270]]
    ];

    function crack(g, width) {
        g.lineJoin = 'miter';
        g.lineCap = 'butt';
        cracks.forEach((points, n) => {
            for (let i = 0; i < points.length - 1; i++) {
                g.lineWidth = Math.max(5, (n < 4 ? width : width * 0.6) * (1 - i * 0.13));
                g.beginPath(); g.moveTo(...points[i]); g.lineTo(...points[i + 1]); g.stroke();
            }
        });
    }

    function broken(g) {
        g.fillStyle = '#5a5a5a';
        g.fillRect(0, 0, SIZE, SIZE);
        g.fillStyle = '#fff';
        whole(g);
        g.strokeStyle = '#000';
        crack(g, 40);
    }

    // A soft copy of a drawing: a canvas filter where there is one (not in Safari), else drawn small and enlarged
    function blurred(source, radius) {
        const c = canvas(), g = c.getContext('2d');
        if ('filter' in g) {
            g.filter = `blur(${radius}px)`;
            g.drawImage(source, 0, 0);
            return c;
        }
        const small = canvas(Math.round(SIZE / radius)), s = small.getContext('2d');
        s.imageSmoothingQuality = 'high';
        s.drawImage(source, 0, 0, small.width, small.height);
        g.imageSmoothingQuality = 'high';
        g.drawImage(small, 0, 0, SIZE, SIZE);
        return c;
    }

    // The colour, the relief and the glow of a side
    function surface(T, draw, light, glow) {
        const raw = canvas(), a = raw.getContext('2d');
        a.fillStyle = '#000';
        a.fillRect(0, 0, SIZE, SIZE);
        a.fillStyle = a.strokeStyle = '#fff';
        draw(a);
        const heights = blurred(raw, 5);
        const from = heights.getContext('2d').getImageData(0, 0, SIZE, SIZE).data;
        const relief = canvas(), r = relief.getContext('2d'), out = r.createImageData(SIZE, SIZE);
        const at = (x, y) => from[(Math.min(SIZE - 1, Math.max(0, y)) * SIZE + Math.min(SIZE - 1, Math.max(0, x))) * 4] / 255;
        for (let y = 0; y < SIZE; y++) {
            for (let x = 0; x < SIZE; x++) {
                const dx = (at(x - 1, y) - at(x + 1, y)) * 9, dy = (at(x, y + 1) - at(x, y - 1)) * 9, l = Math.hypot(dx, dy, 1), i = (y * SIZE + x) * 4;
                out.data[i] = (dx / l * 0.5 + 0.5) * 255;
                out.data[i + 1] = (dy / l * 0.5 + 0.5) * 255;
                out.data[i + 2] = (1 / l * 0.5 + 0.5) * 255;
                out.data[i + 3] = 255;
            }
        }
        r.putImageData(out, 0, 0);
        // The hollows are darker, as on a coin that has passed through many hands
        const worn = canvas(), w = worn.getContext('2d');
        w.drawImage(heights, 0, 0);
        w.globalCompositeOperation = 'multiply';
        w.fillStyle = '#8a6a2a';
        w.fillRect(0, 0, SIZE, SIZE);
        const gold = canvas(), d = gold.getContext('2d');
        d.fillStyle = '#a87820';
        d.fillRect(0, 0, SIZE, SIZE);
        d.globalCompositeOperation = 'screen';
        d.drawImage(worn, 0, 0);
        const lit = canvas(), e = lit.getContext('2d');
        e.fillStyle = '#000';
        e.fillRect(0, 0, SIZE, SIZE);
        e.fillStyle = e.strokeStyle = glow;
        light(e);
        return new T.MeshStandardMaterial({
            map: texture(T, gold, true), normalMap: texture(T, relief), emissiveMap: texture(T, blurred(lit, 3), true),
            metalness: 1, roughness: 0.36, emissive: 0xffffff, emissiveIntensity: 0, envMapIntensity: 1.5
        });
    }

    function texture(T, image, colour) {
        const t = new T.Texture(image);
        if (colour) t.encoding = SRGB;
        t.anisotropy = 8;
        t.needsUpdate = true;
        return t;
    }

    // ----- The coin and its light -----

    // The room reflected by the gold: dark, with a window and a few lamps
    function room(T) {
        const c = canvas(512, 256), g = c.getContext('2d');
        g.fillStyle = '#5b5047';
        g.fillRect(0, 0, 512, 256);
        const lamp = (x, y, w, h, colour) => { g.fillStyle = colour; g.fillRect(x, y, w, h); };
        lamp(0, 0, 512, 26, '#8d7f6c');
        lamp(40, 14, 90, 50, '#fff3da');
        lamp(210, 60, 70, 46, '#ffd9a0');
        lamp(350, 40, 70, 40, '#aab8d8');
        lamp(440, 20, 60, 40, '#ffe9c8');
        const t = texture(T, c, true);
        t.mapping = EQUIRECT;
        return t;
    }

    // The rim: a profile turned around the axis, its edge milled
    function rim(T) {
        const profile = [[0.885, -0.045], [0.915, -0.07], [0.965, -0.075], [0.99, -0.066], [1, -0.05], [1, 0.05], [0.99, 0.066], [0.965, 0.075], [0.915, 0.07], [0.885, 0.045]];
        const turns = 160, points = [], index = [];
        for (let i = 0; i <= turns; i++) {
            const a = i / turns * Math.PI * 2;
            for (const [r, y] of profile) {
                const milled = r > 0.995 && i % 2 ? r * 0.985 : r;
                points.push(Math.sin(a) * milled, y, Math.cos(a) * milled);
            }
        }
        const n = profile.length;
        for (let i = 0; i < turns; i++) {
            for (let j = 0; j < n - 1; j++) {
                const p = i * n + j;
                index.push(p, p + n, p + 1, p + n, p + n + 1, p + 1);
            }
        }
        const shape = new T.BufferGeometry();
        shape.setAttribute('position', new T.BufferAttribute(new Float32Array(points), 3));
        shape.setIndex(index);
        shape.computeVertexNormals();
        // The last turn meets the first one: the same light on both
        const normal = shape.attributes.normal.array, end = turns * n * 3;
        for (let i = 0; i < n * 3; i++) normal[i] = normal[end + i] = (normal[i] + normal[end + i]) / 2;
        return shape;
    }

    // A side: a flat disc with the drawing on it
    function disc(T) {
        const turns = 96, points = [0, 0, 0], normals = [0, 0, 1], uv = [0.5, 0.5], index = [];
        for (let i = 0; i <= turns; i++) {
            const a = i / turns * Math.PI * 2;
            points.push(Math.cos(a) * 0.89, Math.sin(a) * 0.89, 0);
            normals.push(0, 0, 1);
            uv.push(0.5 + Math.cos(a) / 2, 0.5 + Math.sin(a) / 2);
            if (i > 0) index.push(0, i, i + 1);
        }
        const shape = new T.BufferGeometry();
        shape.setAttribute('position', new T.BufferAttribute(new Float32Array(points), 3));
        shape.setAttribute('normal', new T.BufferAttribute(new Float32Array(normals), 3));
        shape.setAttribute('uv', new T.BufferAttribute(new Float32Array(uv), 2));
        shape.setIndex(index);
        return shape;
    }

    async function build() {
        const T = await import(new URL('lib/dice3d/dice-box-threejs.es.js', document.baseURI).href);
        const view = document.createElement('canvas');
        const layer = document.createElement('div');
        layer.className = 'rf-coin3d';
        layer.setAttribute('aria-hidden', 'true');
        layer.appendChild(view);
        document.body.appendChild(layer);

        const renderer = new T.WebGLRenderer({ canvas: view, antialias: true, alpha: true });
        renderer.setClearColor(0x000000, 0);
        renderer.outputEncoding = SRGB;
        renderer.toneMapping = ACES;
        renderer.toneMappingExposure = 1.05;
        renderer.shadowMap.enabled = true;
        renderer.shadowMap.type = SOFT_SHADOWS;

        const scene = new T.Scene();
        scene.environment = room(T);
        const camera = new T.PerspectiveCamera(30, 1, 0.1, 60);
        camera.position.set(0, 7.4, 0.8);
        camera.lookAt(0, 0, 0);

        const sun = new T.SpotLight(0xffe6bd, 1.6, 0, 0.5, 0.6, 0);
        sun.position.set(-4, 9, -3.4);
        sun.castShadow = true;
        sun.shadow.mapSize.width = sun.shadow.mapSize.height = 1024;
        sun.shadow.radius = 6;
        sun.shadow.bias = -0.0005;
        scene.add(sun);
        scene.add(sun.target);

        const table = new T.Mesh(new T.PlaneGeometry(20, 20), new T.ShadowMaterial({ opacity: 0.55 }));
        table.rotation.x = -Math.PI / 2;
        table.receiveShadow = true;
        scene.add(table);

        const coin = new T.Group();
        const flat = disc(T);
        const edge = new T.Mesh(rim(T), new T.MeshStandardMaterial({ color: new T.Color(0.68, 0.38, 0.045), metalness: 1, roughness: 0.3, side: BOTH_SIDES, envMapIntensity: 1.5 }));
        const calm = new T.Mesh(flat, surface(T, whole, symbol, '#ffc94a'));
        const chaos = new T.Mesh(flat, surface(T, broken, g => crack(g, 30), '#ff6a10'));
        calm.rotation.x = -Math.PI / 2;
        calm.position.y = 0.046;
        chaos.rotation.x = Math.PI / 2;
        chaos.position.y = -0.046;
        for (const part of [edge, calm, chaos]) {
            part.castShadow = part.receiveShadow = true;
            coin.add(part);
        }
        coin.position.y = REST;
        scene.add(coin);

        const shard = new T.BufferGeometry();
        shard.setAttribute('position', new T.BufferAttribute(new Float32Array([0, 0.05, 0, 0.045, -0.03, 0, -0.045, -0.03, 0]), 3));
        // Shaders ready before the first toss
        renderer.setSize(64, 64, false);
        renderer.render(scene, camera);
        return { T, layer, renderer, scene, camera, coin, calm, chaos, shard, shadow: table.material };
    }

    async function ready() {
        if (stage && document.body.contains(stage.layer)) return stage;
        loading = loading || build().finally(() => { loading = null; });
        stage = await loading;
        return stage;
    }

    // ----- The toss -----

    function sound(n) {
        if (!window.rfDice3d.settings().sound) return;
        try {
            const a = new Audio(new URL(`lib/dice3d/sounds/dicehit/dicehit_coin${n}.mp3`, document.baseURI).href);
            a.volume = 0.5;
            a.play().catch(() => { });
        } catch { }
    }

    function sparks(s, face) {
        const list = [];
        const colours = face === 'chaos' ? [0xff7a1a, 0xffc46b, 0xd9a63c] : [0xffe08a, 0xffc94a, 0xfff3c8];
        for (let i = 0; i < 46; i++) {
            const m = new s.T.Mesh(s.shard, new s.T.MeshBasicMaterial({ color: colours[i % 3], transparent: true, side: BOTH_SIDES }));
            const a = Math.random() * 6.28, v = 1 + Math.random() * 2.2;
            m.position.set(Math.cos(a) * 0.5, 0.15, Math.sin(a) * 0.5);
            m.scale.setScalar(1 + Math.random() * 1.4);
            m.flight = [Math.cos(a) * v, 2 + Math.random() * 3, Math.sin(a) * v];
            s.scene.add(m);
            list.push(m);
        }
        return list;
    }

    // Shown until the next toss, or for a while after it rests
    function hide(ms) {
        hideTimer = setTimeout(() => {
            if (!stage) return;
            stage.layer.classList.add('fading');
            fadeTimer = setTimeout(() => stage.layer.classList.remove('shown', 'fading'), 350);
        }, ms);
    }

    function flip(s, face) {
        return new Promise(resolve => {
            clearTimeout(hideTimer);
            clearTimeout(fadeTimer);
            const side = Math.min(window.innerWidth, window.innerHeight, 640);
            s.renderer.setPixelRatio(Math.min(2, window.devicePixelRatio || 1));
            s.renderer.setSize(side, side, false);
            s.layer.style.width = s.layer.style.height = `${side}px`;
            s.layer.classList.remove('fading');
            s.layer.classList.add('shown');

            const { coin, calm, chaos } = s;
            const bad = face === 'chaos', bright = bad ? chaos : face === 'boon' ? calm : null;
            const end = bad ? Math.PI : 0, spin = end + 8 * Math.PI, turn = (Math.random() - 0.5) * 1.6;
            calm.material.emissiveIntensity = chaos.material.emissiveIntensity = 0;
            sound(1 + Math.floor(Math.random() * 3));
            const start = performance.now();
            let last = start, landed = 0, bits = [], told = false;
            const step = now => {
                const t = Math.min(1, Math.max(0, (now - start) / 1250)), dt = Math.min(0.04, (now - last) / 1000);
                last = now;
                if (t < 1) {
                    coin.position.y = REST + 4 * 2.6 * t * (1 - t);
                    coin.rotation.set(spin * t, turn * t * (1 - t), Math.sin(t * Math.PI) * 0.35);
                } else {
                    if (!landed) {
                        landed = now;
                        sound(4 + Math.floor(Math.random() * 3));
                        if (bright) bits = sparks(s, face);
                    }
                    const at = (now - landed) / 1000, w = Math.max(0, 1 - at / 0.55);
                    coin.position.y = REST + Math.abs(Math.sin(at * 17)) * 0.16 * w * w;
                    coin.rotation.set(end + Math.sin(at * 30) * 0.13 * w * w, 0, Math.cos(at * 30) * 0.1 * w * w);
                    if (bright) bright.material.emissiveIntensity = Math.min(1, at / 0.25) * (2 + Math.sin(at * 7) * 0.7 * Math.max(0, 1 - at / 2.2));
                    bits = bits.filter(m => {
                        if (at > 1.3) {
                            s.scene.remove(m);
                            m.material.dispose();
                            return false;
                        }
                        m.flight[1] -= 9 * dt;
                        m.position.set(m.position.x + m.flight[0] * dt, Math.max(0.03, m.position.y + m.flight[1] * dt), m.position.z + m.flight[2] * dt);
                        m.rotation.x += 9 * dt;
                        m.rotation.y += 5 * dt;
                        m.material.opacity = Math.max(0, 1 - at / 1.3);
                        return true;
                    });
                    if (at > 0.6 && !told) {
                        // At rest: the app can say what it means
                        told = true;
                        hide(1900);
                        setTimeout(resolve, 0);
                    }
                    if (at > 2.6) return;
                }
                // The higher the coin, the fainter its shadow
                s.shadow.opacity = 0.55 * Math.max(0.1, 1 - (coin.position.y - REST) / 1.8);
                s.renderer.render(s.scene, s.camera);
                requestAnimationFrame(step);
            };
            requestAnimationFrame(step);
            // A tab in the background draws no frames: the result is told anyway
            setTimeout(resolve, 6000);
        });
    }

    return {
        // Tosses the coin on a side already decided ('calm', 'chaos', 'boon') and resolves when it rests: true when it
        // was shown, false when the app is to tell the result by itself. Tosses arriving together follow one another.
        toss(face, options) {
            const dice = window.rfDice3d, s = dice && dice.settings();
            if (!s || !s.enabled || !dice.available() || document.hidden || (options && options.remote && !s.others)) return Promise.resolve(false);
            const run = queue.then(async () => {
                await flip(await ready(), face);
                // The next toss waits for this one to be seen
                queue = queue.then(() => new Promise(r => setTimeout(r, 900)));
                return true;
            }).catch(() => false);
            queue = run.then(() => { }, () => { });
            return run;
        }
    };
})();
