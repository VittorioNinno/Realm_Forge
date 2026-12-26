// RealmForge offline: the files of the app are kept at install (the app opens without network), and the characters
// and their rules read last are kept too, so that a sheet opens offline; the network wins whenever it answers.
self.importScripts('./service-worker-assets.js');
// A new version takes over at once (the page reloads on it): a published update reaches the app at the next opening
self.addEventListener('install', event => event.waitUntil(onInstall().then(() => self.skipWaiting())));
self.addEventListener('activate', event => event.waitUntil(onActivate().then(() => self.clients.claim())));
self.addEventListener('fetch', event => event.respondWith(onFetch(event)));
self.addEventListener('message', event => {
    if (event.data === 'rf-forget') {
        event.waitUntil(caches.delete(apiCacheName));
    }
});

const cacheNamePrefix = 'offline-cache-';
const cacheName = `${cacheNamePrefix}${self.assetsManifest.version}`;
const apiCacheName = 'rf-api-v1';
const offlineAssetsInclude = [/\.dll$/, /\.pdb$/, /\.wasm/, /\.html/, /\.js$/, /\.json$/, /\.css$/, /\.woff2?$/, /\.png$/, /\.jpe?g$/, /\.gif$/, /\.ico$/, /\.blat$/, /\.dat$/, /\.webmanifest$/];
// The backstory assistant's language model library (7 MB) is fetched only by who opens the assistant, not installed by all
const offlineAssetsExclude = [/^service-worker\.js$/, /^lib\/webllm\//, /^scheduler\//, /^lorebinder\//];
const base = '/';
const baseUrl = new URL(base, self.origin);
const manifestUrlList = self.assetsManifest.assets.map(asset => new URL(asset.url, baseUrl).href);

// The answers of the API kept for offline: a character, the list, the rules of an edition
const apiKept = [/\/api\/characters\/[0-9a-f-]{36}$/i, /\/api\/characters\/context\?/i, /\/api\/characters(\?|$)/i];

async function onInstall() {
    const assetsRequests = self.assetsManifest.assets
        .filter(asset => offlineAssetsInclude.some(pattern => pattern.test(asset.url)))
        .filter(asset => !offlineAssetsExclude.some(pattern => pattern.test(asset.url)))
        .filter(asset => asset.url !== 'index.html')
        .map(asset => new Request(asset.url, { integrity: asset.hash, cache: 'no-cache' }));
    const cache = await caches.open(cacheName);
    await cache.addAll(assetsRequests);
    // index.html is versioned again after the publish (the stylesheet link): it is kept without its hash. The host
    // answers /index.html with a redirect to /: the page is asked at / and kept as a plain answer, because a
    // redirected answer given to a navigation makes the browser refuse the page (ERR_FAILED)
    const index = await fetch(new Request(base, { cache: 'no-cache' }));
    if (!index.ok) {
        throw new Error(`index.html: ${index.status}`);
    }
    await cache.put('index.html', await plain(index));
}

// An answer as it is, without the trace of a redirect
async function plain(response) {
    if (!response.redirected) {
        return response;
    }
    return new Response(await response.blob(), { status: response.status, statusText: response.statusText, headers: response.headers });
}

async function onActivate() {
    const cacheKeys = await caches.keys();
    await Promise.all(cacheKeys
        .filter(key => key.startsWith(cacheNamePrefix) && key !== cacheName)
        .map(key => caches.delete(key)));
}

async function onFetch(event) {
    const request = event.request;
    if (request.method !== 'GET') {
        return fetch(request);
    }
    const url = new URL(request.url);
    if (apiKept.some(pattern => pattern.test(url.pathname + url.search))) {
        const cache = await caches.open(apiCacheName);
        try {
            const response = await fetch(request);
            if (response.ok) {
                cache.put(request, response.clone());
            }
            return response;
        } catch (error) {
            const kept = await cache.match(request);
            if (kept) {
                return kept;
            }
            throw error;
        }
    }
    // The D&D Session Scheduler and Lorebinder are pages of their own, not routes of the app: always asked to the host
    if (url.origin !== self.origin || url.pathname.startsWith('/scheduler/') || url.pathname.startsWith('/lorebinder/')) {
        return fetch(request);
    }
    const shouldServeIndexHtml = request.mode === 'navigate' && !manifestUrlList.some(u => u === request.url);
    const cache = await caches.open(cacheName);
    // The stylesheet is asked with its version (css/app.css?v=…): kept without it
    const cached = await cache.match(shouldServeIndexHtml ? 'index.html' : request, { ignoreSearch: true });
    if (cached) {
        // Kept by an earlier version that stored a redirected answer: cleaned before it reaches a navigation
        return request.mode === 'navigate' ? plain(cached) : cached;
    }
    return fetch(request);
}

// Push notifications: a message of the site (title, text, the page to open, a tag that replaces the older one) is shown
// even with the app closed; a tap opens the page, in a window of the app already open when there is one
self.addEventListener('push', event => {
    let data = {};
    try { data = event.data ? event.data.json() : {}; } catch { data = { body: event.data ? event.data.text() : '' }; }
    event.waitUntil(self.registration.showNotification(data.title || 'RealmForge', {
        body: data.body || '',
        icon: 'img/icon-192.png',
        badge: 'img/icon-192.png',
        tag: data.tag || undefined,
        renotify: !!data.tag,
        data: { url: data.url || '' }
    }));
});
self.addEventListener('notificationclick', event => {
    event.notification.close();
    const target = new URL(event.notification.data && event.notification.data.url || '', self.registration.scope).href;
    event.waitUntil(self.clients.matchAll({ type: 'window', includeUncontrolled: true }).then(windows => {
        const open = windows.find(w => w.url.startsWith(self.registration.scope));
        if (open) {
            return open.focus().then(w => (w && 'navigate' in w ? w.navigate(target) : null)).catch(() => self.clients.openWindow(target));
        }
        return self.clients.openWindow(target);
    }));
});
