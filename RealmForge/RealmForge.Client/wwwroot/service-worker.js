// While developing nothing is cached: the published worker (service-worker.published.js) keeps the app offline
self.addEventListener('fetch', () => { });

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
