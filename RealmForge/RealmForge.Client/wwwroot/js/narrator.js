// The narrator: reads a text aloud on this device, with a voice of the browser or, when the player set their own key,
// with ElevenLabs. The key stays in this browser only (localStorage): it is sent to ElevenLabs and to nobody else, never
// to the RealmForge server. Long texts are read in pieces, one after the other; stop() cuts the reading at once.
window.rfNarrator = (() => {
    const settingsKey = 'rf-narrator';
    const secretKey = 'rf-narrator-key';
    const api = 'https://api.elevenlabs.io/v1';
    let audio = null;
    let token = 0;

    function load() {
        try { return Object.assign({ engine: 'browser', voice: '', rate: 1, elVoice: '', elModel: 'eleven_multilingual_v2' }, JSON.parse(localStorage.getItem(settingsKey) || '{}')); }
        catch { return { engine: 'browser', voice: '', rate: 1, elVoice: '', elModel: 'eleven_multilingual_v2' }; }
    }

    function key() {
        try { return localStorage.getItem(secretKey) || ''; } catch { return ''; }
    }

    // The voices of the browser (they may arrive a moment after the page)
    function browserVoices() {
        if (!('speechSynthesis' in window)) return Promise.resolve([]);
        const list = speechSynthesis.getVoices();
        if (list.length) return Promise.resolve(list);
        return new Promise(resolve => {
            const done = () => resolve(speechSynthesis.getVoices());
            speechSynthesis.addEventListener('voiceschanged', done, { once: true });
            setTimeout(done, 1500);
        });
    }

    // How natural a voice sounds: the neural voices of Edge ("Online (Natural)") first, then the voices of the network
    // (Google), the other online ones, and last the old voices installed on the system
    function quality(v) {
        const name = v.name || '';
        if (/natural/i.test(name)) return 3;
        if (/google/i.test(name) || /online/i.test(name)) return 2;
        if (!v.localService) return 1;
        return 0;
    }

    function best(voices, lang) {
        return voices.filter(v => (v.lang || '').toLowerCase().startsWith(lang)).sort((a, b) => quality(b) - quality(a))[0] || null;
    }

    // Pieces of at most max characters, cut at the end of a sentence when there is one
    function pieces(text, max) {
        const out = [];
        let rest = text.trim();
        while (rest.length > max) {
            let cut = Math.max(rest.lastIndexOf('. ', max), rest.lastIndexOf('! ', max), rest.lastIndexOf('? ', max), rest.lastIndexOf('\n', max));
            if (cut < max / 3) cut = rest.lastIndexOf(' ', max);
            if (cut <= 0) cut = max;
            out.push(rest.slice(0, cut + 1).trim());
            rest = rest.slice(cut + 1).trim();
        }
        if (rest.length) out.push(rest);
        return out;
    }

    async function speakBrowser(text, lang, mine) {
        if (!('speechSynthesis' in window)) throw new Error('unsupported');
        const s = load();
        const voices = await browserVoices();
        const voice = voices.find(v => v.voiceURI === s.voice) || best(voices, lang);
        speechSynthesis.cancel();
        for (const piece of pieces(text, 220)) {
            if (mine !== token) return;
            await new Promise(resolve => {
                const u = new SpeechSynthesisUtterance(piece);
                if (voice) { u.voice = voice; u.lang = voice.lang; } else { u.lang = lang === 'it' ? 'it-IT' : 'en-GB'; }
                u.rate = Math.min(2, Math.max(0.5, Number(s.rate) || 1));
                u.onend = u.onerror = resolve;
                speechSynthesis.speak(u);
            });
        }
    }

    async function speakEleven(text, mine) {
        const s = load();
        const k = key();
        if (!k || !s.elVoice) throw new Error('not set');
        for (const piece of pieces(text, 2400)) {
            if (mine !== token) return;
            const response = await fetch(`${api}/text-to-speech/${encodeURIComponent(s.elVoice)}`, {
                method: 'POST',
                headers: { 'xi-api-key': k, 'Content-Type': 'application/json', 'Accept': 'audio/mpeg' },
                body: JSON.stringify({ text: piece, model_id: s.elModel || 'eleven_multilingual_v2' })
            });
            if (!response.ok) throw new Error(`elevenlabs ${response.status}`);
            const url = URL.createObjectURL(await response.blob());
            if (mine !== token) { URL.revokeObjectURL(url); return; }
            await new Promise(resolve => {
                audio = new Audio(url);
                audio.playbackRate = Math.min(2, Math.max(0.5, Number(s.rate) || 1));
                audio.onended = audio.onerror = () => { URL.revokeObjectURL(url); resolve(); };
                audio.play().catch(() => resolve());
            });
        }
    }

    function stop() {
        token++;
        if ('speechSynthesis' in window) speechSynthesis.cancel();
        if (audio) { audio.pause(); audio = null; }
    }

    return {
        // The settings of this device (engine, voice of the browser, speed, voice and model of ElevenLabs)
        settings: load,

        save(settings) {
            try { localStorage.setItem(settingsKey, JSON.stringify(Object.assign(load(), settings))); } catch { }
        },

        // Whether a key of ElevenLabs is kept in this browser (the key itself never leaves this script)
        hasKey() { return key().length > 0; },

        setKey(value) {
            try { if (value) localStorage.setItem(secretKey, value.trim()); else localStorage.removeItem(secretKey); } catch { }
        },

        // The voices of the browser for a language ("it", "en"): name and id
        async voices(lang) {
            const list = await browserVoices();
            return list.filter(v => !lang || (v.lang || '').toLowerCase().startsWith(lang))
                .sort((a, b) => quality(b) - quality(a) || a.name.localeCompare(b.name))
                .map(v => ({ id: v.voiceURI, name: `${v.name} (${v.lang})`, natural: quality(v) >= 2 }));
        },

        // The voices of the ElevenLabs account of the key ({ voices: [name, id] }), or why it was refused ({ error }):
        // "invalid_api_key", "missing_permissions", "network" or the code ElevenLabs gives
        async elevenVoices() {
            const k = key();
            if (!k) return { error: 'invalid_api_key' };
            try {
                const response = await fetch(`${api}/voices`, { headers: { 'xi-api-key': k } });
                if (!response.ok) {
                    let reason = `http_${response.status}`;
                    try {
                        const body = await response.json();
                        const detail = body && body.detail;
                        reason = (detail && (detail.status || detail.code)) || reason;
                        if (/permission/i.test(JSON.stringify(detail || ''))) reason = 'missing_permissions';
                    } catch { }
                    return { error: reason };
                }
                const data = await response.json();
                // The labels of a voice, readable: no language codes, words instead of underscores
                const labels = v => Object.entries(v.labels || {})
                    .filter(([k, x]) => k !== 'language' && typeof x === 'string' && x.length > 2 && x.length < 30)
                    .map(([, x]) => x.replace(/_/g, ' '))
                    .slice(0, 3);
                return {
                    voices: (data.voices || []).map(v => {
                        const [title, ...rest] = (v.name || '').split(' - ');
                        return { id: v.voice_id, name: title.trim(), note: rest.join(' - ').trim(), preview: v.preview_url || '', tags: labels(v) };
                    })
                };
            } catch { return { error: 'network' }; }
        },

        // Reads a text aloud; resolves when it is over or stopped. "ok", "stopped", or an error code
        async speak(text, lang) {
            stop();
            const mine = token;
            const s = load();
            try {
                if (s.engine === 'eleven' && key() && s.elVoice) await speakEleven(text, mine);
                else await speakBrowser(text, lang, mine);
                return mine === token ? 'ok' : 'stopped';
            } catch (e) {
                return String(e && e.message || e).startsWith('elevenlabs 401') ? 'key' : 'failed';
            }
        },

        // Plays the free sample of an ElevenLabs voice (no credits); resolves when it ends or is stopped
        preview(url) {
            stop();
            if (!url) return Promise.resolve();
            const mine = token;
            return new Promise(resolve => {
                audio = new Audio(url);
                audio.onended = audio.onerror = () => resolve(mine === token ? 'ok' : 'stopped');
                audio.play().catch(() => resolve('failed'));
            });
        },

        // Reads a short text with one voice of the browser, whatever voice is chosen
        async previewBrowser(id, text, lang) {
            stop();
            const mine = token;
            const voices = await browserVoices();
            const voice = voices.find(v => v.voiceURI === id) || best(voices, lang);
            if (!('speechSynthesis' in window)) return 'failed';
            await new Promise(resolve => {
                const u = new SpeechSynthesisUtterance(text);
                if (voice) { u.voice = voice; u.lang = voice.lang; }
                u.rate = Math.min(2, Math.max(0.5, Number(load().rate) || 1));
                u.onend = u.onerror = resolve;
                speechSynthesis.speak(u);
            });
            return mine === token ? 'ok' : 'stopped';
        },

        stop
    };
})();
