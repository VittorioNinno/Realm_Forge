// Push notifications of this browser: whether it can receive them, its subscription to the push service of the
// browser (with the public key of the site) and its removal. The service worker shows the messages.
window.rfPush = (() => {
    function supported() {
        return 'serviceWorker' in navigator && 'PushManager' in window && 'Notification' in window;
    }

    function keyBytes(base64url) {
        const padded = (base64url + '='.repeat((4 - base64url.length % 4) % 4)).replace(/-/g, '+').replace(/_/g, '/');
        const raw = atob(padded);
        return Uint8Array.from(raw, c => c.charCodeAt(0));
    }

    function encode(buffer) {
        const bytes = new Uint8Array(buffer);
        let s = '';
        for (const b of bytes) s += String.fromCharCode(b);
        return btoa(s).replace(/\+/g, '-').replace(/\//g, '_').replace(/=+$/, '');
    }

    function describe(subscription) {
        return subscription ? { endpoint: subscription.endpoint, p256dh: encode(subscription.getKey('p256dh')), auth: encode(subscription.getKey('auth')) } : null;
    }

    async function registration() {
        const ready = navigator.serviceWorker.ready;
        const timeout = new Promise(resolve => setTimeout(() => resolve(null), 8000));
        return await Promise.race([ready, timeout]);
    }

    return {
        // "unsupported", "denied", "default" or "granted"
        state() {
            if (!supported()) return 'unsupported';
            return Notification.permission;
        },

        // The subscription of this browser, or null
        async current() {
            if (!supported()) return null;
            const reg = await registration();
            if (!reg) return null;
            return describe(await reg.pushManager.getSubscription());
        },

        // Asks the permission and subscribes this browser with the key of the site: the subscription, or null
        async subscribe(publicKey) {
            if (!supported()) return null;
            const permission = await Notification.requestPermission();
            if (permission !== 'granted') return null;
            const reg = await registration();
            if (!reg) return null;
            let subscription = await reg.pushManager.getSubscription();
            if (!subscription) {
                subscription = await reg.pushManager.subscribe({ userVisibleOnly: true, applicationServerKey: keyBytes(publicKey) });
            }
            return describe(subscription);
        },

        // Removes the subscription of this browser: its address, or null when there was none
        async unsubscribe() {
            if (!supported()) return null;
            const reg = await registration();
            const subscription = reg ? await reg.pushManager.getSubscription() : null;
            if (!subscription) return null;
            const endpoint = subscription.endpoint;
            await subscription.unsubscribe();
            return endpoint;
        }
    };
})();
