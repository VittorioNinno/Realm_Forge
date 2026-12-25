import { api } from './api.js';

/** Errore nel leggere un documento di RealmForge (status HTTP, 0 se il server non risponde). */
export class CloudError extends Error {
  constructor(status) {
    super(status === 404 ? 'documento non trovato' : status === 401 ? 'accesso richiesto' : `errore ${status}`);
    this.status = status;
  }
}

/**
 * Sorgente del documento salvata su RealmForge (al posto del browser): legge il documento e i suoi permessi,
 * salva le modifiche indicando la versione da cui partono. Se qualcun altro ha salvato nel frattempo il server
 * rifiuta (409) e i salvataggi si fermano, per non sovrascrivere il suo lavoro.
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
      try { response = await api('PUT', path, { content: text, baseVersion: version }); } catch { /* rete assente */ }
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
      // si riprova da soli fra qualche secondo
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

    /** Il documento letto, nella forma in cui il Store lo salverebbe: senza modifiche non si salva. */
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
