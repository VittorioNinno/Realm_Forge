// The narrator: reads a text aloud on this device, with a voice of the browser or, when the player set their own key,
// with ElevenLabs. The key stays in this browser only (localStorage): it is sent to ElevenLabs and to nobody else, never
// to the RealmForge server. Long texts are read in pieces, one after the other; stop() cuts the reading at once.
window.rfNarrator = (() => {
    const settingsKey = 'rf-narrator';
    const secretKey = 'rf-narrator-key';
    const lockedKey = 'rf-narrator-locked';
    const api = 'https://api.elevenlabs.io/v1';
    let audio = null;
    let token = 0;
    let failure = '';
    const listenKey = 'rf-narrator-table';

    function load() {
        try { return Object.assign({ engine: 'browser', voice: '', rate: 1, elVoice: '', elModel: 'eleven_multilingual_v2' }, JSON.parse(localStorage.getItem(settingsKey) || '{}')); }
        catch { return { engine: 'browser', voice: '', rate: 1, elVoice: '', elModel: 'eleven_multilingual_v2' }; }
    }

    function key() {
        try { return localStorage.getItem(secretKey) || ''; } catch { return ''; }
    }

    // The ElevenLabs voices this account could not use (a voice of the library on the free plan)
    function locked() {
        try { return JSON.parse(localStorage.getItem(lockedKey) || '[]'); } catch { return []; }
    }

    function lock(id, on) {
        try {
            const list = locked().filter(x => x !== id);
            if (on) list.push(id);
            localStorage.setItem(lockedKey, JSON.stringify(list));
        } catch { }
    }

    // Why ElevenLabs refused to read: a short code from the status of the answer and its detail
    async function reason(response) {
        let status = '';
        let message = '';
        try {
            const body = await response.json();
            status = String(body?.detail?.status || body?.detail?.code || '');
            message = String(body?.detail?.message || body?.detail || '');
        } catch { }
        const all = `${status} ${message}`.toLowerCase();
        if (all.includes('quota')) return 'quota';
        if (response.status === 402 || all.includes('paid_plan') || all.includes('payment_required') || all.includes('library voice') || all.includes('upgrade')) return 'paid';
        if (all.includes('unusual_activity')) return 'unusual';
        if (all.includes('missing_permissions')) return 'permissions';
        if (response.status === 404 || all.includes('voice_not_found')) return 'voice';
        if (response.status === 429 || all.includes('too_many')) return 'busy';
        if (response.status === 401) return 'key';
        return `http_${response.status}`;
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
            await new Promise((resolve, reject) => {
                const u = new SpeechSynthesisUtterance(piece);
                if (voice) { u.voice = voice; u.lang = voice.lang; } else { u.lang = lang === 'it' ? 'it-IT' : 'en-GB'; }
                u.rate = Math.min(2, Math.max(0.5, Number(s.rate) || 1));
                u.onend = resolve;
                // A page nobody touched yet may not speak
                u.onerror = e => e.error === 'not-allowed' ? reject({ narrator: 'blocked' }) : resolve();
                speechSynthesis.speak(u);
            });
        }
    }

    // The longest text ElevenLabs is asked to read at a time
    const elevenPiece = 2400;

    // The audio of a piece of text, made by ElevenLabs with the key and the voice of this browser
    async function makeEleven(piece, format) {
        const s = load();
        const k = key();
        if (!k || !s.elVoice) throw new Error('not set');
        const response = await fetch(`${api}/text-to-speech/${encodeURIComponent(s.elVoice)}${format ? `?output_format=${format}` : ''}`, {
            method: 'POST',
            headers: { 'xi-api-key': k, 'Content-Type': 'application/json', 'Accept': 'audio/mpeg' },
            body: JSON.stringify({ text: piece, model_id: s.elModel || 'eleven_multilingual_v2' })
        });
        if (!response.ok) {
            const code = await reason(response);
            if (code === 'paid') lock(s.elVoice, true);
            throw { narrator: code };
        }
        lock(s.elVoice, false);
        return response.blob();
    }

    async function speakEleven(text, mine) {
        const s = load();
        for (const piece of pieces(text, elevenPiece)) {
            if (mine !== token) return;
            const url = URL.createObjectURL(await makeEleven(piece));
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

        // The ElevenLabs voices this account could not use
        locked() { return locked(); },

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

        // The voices of the ElevenLabs account of the key ({ voices, tier }), or why it was refused ({ error }):
        // "invalid_api_key", "missing_permissions", "network" or the code ElevenLabs gives. tier is the plan of the
        // account ("free", "starter"...), or null when the key may not read it; a voice is "locked" when that plan
        // does not allow it (the voices of the Voice Library on the free plan), "refused" when ElevenLabs refused it
        async elevenVoices() {
            const k = key();
            if (!k) return { error: 'invalid_api_key' };
            try {
                const [response, plan] = await Promise.all([
                    fetch(`${api}/voices`, { headers: { 'xi-api-key': k } }),
                    fetch(`${api}/user/subscription`, { headers: { 'xi-api-key': k } })
                        .then(r => r.ok ? r.json() : null)
                        .catch(() => null)
                ]);
                const tier = plan && typeof plan.tier === 'string' ? plan.tier.toLowerCase() : null;
                const free = tier === 'free';
                // A voice saved from the Voice Library: shared by someone else, neither a default voice nor one of the account
                const library = v => v.category !== 'premade' && v.is_owner !== true && !!(v.sharing && (v.sharing.public_owner_id || v.sharing.original_voice_id));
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
                const shut = locked();
                // The labels of a voice, readable: no language codes, words instead of underscores
                // One label of a voice for the filters (gender, age, accent, use case), readable, or ''
                const word = (v, name) => {
                    const x = v.labels && v.labels[name];
                    return typeof x === 'string' ? x.replace(/_/g, ' ').trim().toLowerCase() : '';
                };
                const labels = v => Object.entries(v.labels || {})
                    .filter(([k, x]) => k !== 'language' && typeof x === 'string' && x.length > 2 && x.length < 30)
                    .map(([, x]) => x.replace(/_/g, ' '))
                    .slice(0, 3);
                return {
                    voices: (data.voices || []).map(v => {
                        const [title, ...rest] = (v.name || '').split(' - ');
                        return {
                            id: v.voice_id, name: title.trim(), note: rest.join(' - ').trim(), preview: v.preview_url || '', tags: labels(v),
                            gender: word(v, 'gender'), age: word(v, 'age'), accent: word(v, 'accent'), useCase: word(v, 'use_case'),
                            kind: v.category === 'premade' ? 'premade' : library(v) ? 'library' : 'mine',
                            locked: free && (library(v) || !!(v.sharing && v.sharing.free_users_allowed === false)),
                            refused: shut.includes(v.voice_id)
                        };
                    }),
                    tier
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
                return e && e.narrator ? e.narrator : 'failed';
            }
        },

        // A reading for the whole table: how many pieces of audio this browser makes for it with ElevenLabs (0: the
        // voices of the browsers read it, each screen by itself), and the speed chosen here
        tablePlan(text) {
            const s = load();
            const eleven = s.engine === 'eleven' && key() && s.elVoice;
            return { pieces: eleven ? pieces(text, elevenPiece).length : 0, rate: Number(s.rate) || 1 };
        },

        // The audio of one piece of it, or null (tableFailure says why)
        async tableMake(text, index) {
            failure = '';
            try {
                const blob = await makeEleven(pieces(text, elevenPiece)[index], 'mp3_44100_64');
                return new Uint8Array(await blob.arrayBuffer());
            } catch (e) {
                failure = e && e.narrator ? e.narrator : 'failed';
                return null;
            }
        },

        tableFailure() { return failure; },

        // A reading of the table on this screen, in the voice of the browser: "ok", "stopped", "blocked" (nobody touched
        // the page yet, the browser keeps it silent) or "failed"
        async tableSpeak(text, lang) {
            stop();
            const mine = token;
            try {
                await speakBrowser(text, lang, mine);
                return mine === token ? 'ok' : 'stopped';
            } catch (e) {
                return e && e.narrator ? e.narrator : 'failed';
            }
        },

        // One piece of its audio
        async tablePlay(bytes, rate) {
            stop();
            const mine = token;
            const url = URL.createObjectURL(new Blob([bytes], { type: 'audio/mpeg' }));
            const playing = audio = new Audio(url);
            playing.playbackRate = Math.min(2, Math.max(0.5, Number(rate) || 1));
            const result = await new Promise(resolve => {
                playing.onended = () => resolve('ok');
                playing.onpause = () => { if (mine !== token) resolve('stopped'); };
                playing.onerror = () => resolve('failed');
                playing.play().catch(e => resolve(mine !== token ? 'stopped' : e && e.name === 'NotAllowedError' ? 'blocked' : 'failed'));
            });
            URL.revokeObjectURL(url);
            return mine === token ? result : 'stopped';
        },

        // Whether this screen plays the readings of the table: true, false, or null when nobody chose
        tableListens() {
            try { const v = localStorage.getItem(listenKey); return v === null ? null : v === '1'; } catch { return null; }
        },

        setTableListens(on) {
            try { localStorage.setItem(listenKey, on ? '1' : '0'); } catch { }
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
