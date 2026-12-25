/*
 * Saving the document in the browser.
 * IndexedDB (hundreds of MB available) is used instead of localStorage, which stops at about 5 MB and fills quickly
 * with embedded pictures. When IndexedDB is not available, localStorage is used.
 */
const DB_NAME = 'lorebinder';
const STORE = 'documenti';

let dbPromise = null;
function openDb() {
  if (!('indexedDB' in globalThis)) return Promise.reject(new Error('IndexedDB non disponibile'));
  dbPromise ??= new Promise((resolve, reject) => {
    const req = indexedDB.open(DB_NAME, 1);
    req.onupgradeneeded = () => req.result.createObjectStore(STORE);
    req.onsuccess = () => resolve(req.result);
    req.onerror = () => reject(req.error);
    req.onblocked = () => reject(new Error('IndexedDB bloccato'));
  });
  return dbPromise;
}

function run(mode, fn) {
  return openDb().then((db) => new Promise((resolve, reject) => {
    const tx = db.transaction(STORE, mode);
    const req = fn(tx.objectStore(STORE));
    tx.oncomplete = () => resolve(req.result);
    tx.onerror = () => reject(tx.error);
    tx.onabort = () => reject(tx.error);
  }));
}

export const storage = {
  /** Reads the saved text (IndexedDB, then an old save in localStorage). */
  async read(key) {
    try {
      const value = await run('readonly', (s) => s.get(key));
      if (value != null) return value;
    } catch { /* localStorage is tried */ }
    try { return localStorage.getItem(key); } catch { return null; }
  },

  /** Writes the text; returns true when the save succeeded. */
  async write(key, text) {
    try {
      await run('readwrite', (s) => s.put(text, key));
      // the old save in localStorage is no longer needed and would take up room
      try { localStorage.removeItem(key); } catch { /* ignored */ }
      return true;
    } catch {
      try { localStorage.setItem(key, text); return true; } catch { return false; }
    }
  },

  /** Asks the browser not to clear the data when the disk runs out of space. */
  persist() { try { navigator.storage?.persist?.(); } catch { /* ignored */ } },
};
