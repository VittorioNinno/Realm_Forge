import { api } from './api.js';

/** An error reading a RealmForge document (HTTP status, 0 when the server does not answer). */
export class CloudError extends Error {
  constructor(status) {
    super(status === 404 ? 'documento non trovato' : status === 401 ? 'accesso richiesto' : `errore ${status}`);
    this.status = status;
  }
}

/**
 * A document source kept on RealmForge (instead of the browser): it reads the document and its permissions and saves
 * the changes with the version they start from. When someone else saved in the meantime the server refuses (409) and
 * the saves stop, so that their work is not overwritten.
 */
export function cloudSource(id, status) {
  let version = null;
  let saved = null;
  let pending = null;
  let running = null;
  let stopped = false;
  let retry = null;

  const path = `api/lore/${encodeURIComponent(id)}`;

  async function drain() {
    while (pending !== null && !stopped) {
      const text = pending;
      pending = null;
      status.set('saving');
      let response = null;
      try { response = await api('PUT', path, { content: text, baseVersion: version }); } catch { /* no network */ }
      if (response?.ok) {
        const body = await response.json();
        version = body.version;
        saved = text;
        continue;
      }
      if (response?.status === 409) {
        stopped = true;
        status.set('conflict');
        return false;
      }
      pending ??= text;
      status.set('error', response?.status ?? 0);
      // tried again by itself in a few seconds
      clearTimeout(retry);
      retry = setTimeout(() => { if (pending !== null) source.write(pending); }, 5000);
      return false;
    }
    if (!stopped) status.set('saved');
    return true;
  }

  const source = {
    local: false,
    delay: 1200,
    id,
    meta: null,
    get dirty() { return pending !== null || running !== null; },

    async read() {
      let response;
      try { response = await api('GET', path); } catch { throw new CloudError(0); }
      if (!response.ok) throw new CloudError(response.status);
      const meta = await response.json();
      version = meta.version;
      saved = meta.content;
      source.meta = meta;
      status.set(meta.canEdit ? 'saved' : 'readonly', meta);
      return meta.content;
    },

    /** The document read, in the form the Store would save it: without changes nothing is saved. */
    loaded(text) { saved = text; },

    async write(text) {
      if (!source.meta?.canEdit || stopped || text === saved) return true;
      pending = text;
      if (!running) running = drain().finally(() => { running = null; });
      return running;
    },
  };

  window.addEventListener('beforeunload', (e) => {
    if (source.dirty && !stopped) { e.preventDefault(); e.returnValue = ''; }
  });
  return source;
}
