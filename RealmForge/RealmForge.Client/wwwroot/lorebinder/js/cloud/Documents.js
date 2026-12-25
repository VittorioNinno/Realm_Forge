/*
 * The documents of Lorebinder on RealmForge: the save status in the top bar and the "Documenti" dialog.
 */
import { api, signedIn } from './api.js';
import { esc } from '../utils/format.js';

const $ = (id) => document.getElementById(id);

const LABELS = {
  local: ['Solo in questo browser', 'Il documento è salvato in questo browser. Da "Documenti" puoi salvarlo su RealmForge.'],
  saved: ['Salvato su RealmForge', 'Le modifiche si salvano da sole sul tuo account.'],
  saving: ['Salvataggio…', 'Salvataggio su RealmForge in corso.'],
  readonly: ['Sola lettura', 'Il master ha condiviso questo documento: puoi leggerlo, stamparlo ed esportarlo.'],
  conflict: ['Modificato altrove', 'Qualcun altro ha salvato il documento dopo di te: ricarica la pagina.'],
  error: ['Non salvato', 'RealmForge non risponde: riprovo fra pochi secondi.'],
  login: ['Accedi di nuovo', 'La sessione di RealmForge è scaduta: accedi di nuovo per salvare.'],
};

/** The indicator in the top bar: where the document is saved, and whether it is saved. */
export class CloudStatus {
  constructor(element) {
    this.element = element;
    this.warned = false;
  }

  set(state, detail) {
    if (state === 'error' && detail === 401) state = 'login';
    const [text, title] = LABELS[state] ?? LABELS.local;
    this.element.hidden = false;
    this.element.dataset.state = state;
    this.element.textContent = text;
    this.element.title = title;
    if (state === 'conflict' && !this.warned) {
      this.warned = true;
      alert('Qualcun altro ha salvato questo documento mentre lo modificavi: le tue ultime modifiche NON sono state salvate.\n'
        + 'Usa "Esporta JSON" se vuoi tenerle, poi ricarica la pagina per vedere la versione aggiornata.');
    }
  }
}

const when = (iso) => {
  try { return new Date(iso).toLocaleString('it-IT', { dateStyle: 'short', timeStyle: 'short' }); } catch { return ''; }
};
const size = (n) => (n >= 1_000_000 ? `${(n / 1_000_000).toFixed(1)} MB` : `${Math.max(1, Math.round(n / 1000))} KB`);

/**
 * The "Documenti" dialog: the documents saved on RealmForge (personal and of the campaigns), the one of this browser,
 * moving a browser document to the server, and creating a new one.
 */
export class Documents {
  constructor(store, source) {
    this.store = store;
    this.source = source;
    this.dialog = $('docs-dialog');
    $('btn-docs').onclick = () => this.open();
    this.dialog.addEventListener('click', (e) => this.#onClick(e));
  }

  async open() {
    this.dialog.querySelector('.docs-body').innerHTML = '<p class="hint">Caricamento…</p>';
    if (!this.dialog.open) this.dialog.showModal();
    if (!signedIn()) return this.#render(null);
    let list = null;
    try {
      const response = await api('GET', 'api/lore');
      if (response.ok) list = await response.json();
      else if (response.status === 401) return this.#render(null);
    } catch { /* the server does not answer */ }
    this.#render(list ?? 'error');
  }

  #render(list) {
    const body = this.dialog.querySelector('.docs-body');
    const cloud = this.source?.meta;
    const current = cloud
      ? `<p class="docs-current">Stai ${cloud.canEdit ? 'modificando' : 'leggendo'} <strong>${esc(cloud.title)}</strong>`
        + (cloud.campaignName ? `, della campagna <strong>${esc(cloud.campaignName)}</strong>` : ', salvato sul tuo account') + '.</p>'
      : '<p class="docs-current">Stai modificando il documento salvato <strong>in questo browser</strong>.</p>';
    const browser = cloud
      ? '<p><a class="btn" href="./" data-test="lore-local">Apri il documento di questo browser</a></p>'
      : '';
    if (list === null) {
      body.innerHTML = `${current}${browser}
        <p class="hint">Accedi a RealmForge per salvare i documenti sul tuo account, ritrovarli da ogni dispositivo e condividerli con la tua campagna.</p>
        <p><a class="btn primary" href="/account">Accedi a RealmForge</a></p>`;
      return;
    }
    if (list === 'error') {
      body.innerHTML = `${current}${browser}<p class="hint">RealmForge non risponde: riprova fra poco.</p>`;
      return;
    }
    const actions = `<div class="docs-actions">
        ${cloud ? '' : '<button type="button" class="primary" data-doc-action="upload" data-test="lore-upload">Salva questo documento su RealmForge</button>'}
        <button type="button" data-doc-action="new" data-test="lore-new">Nuovo documento su RealmForge</button>
      </div>`;
    const groups = new Map();
    for (const doc of list) {
      const key = doc.campaignId ? `Campagna: ${doc.campaignName ?? ''}` : 'I tuoi documenti';
      if (!groups.has(key)) groups.set(key, []);
      groups.get(key).push(doc);
    }
    const rows = [...groups].map(([title, docs]) => `<h3>${esc(title)}</h3><ul class="docs-list">${docs.map((d) => `
        <li data-test="lore-doc">
          <span class="docs-title">${esc(d.title)}${d.id === cloud?.id ? ' <em>(aperto)</em>' : ''}</span>
          <span class="docs-meta">${when(d.updatedAt)} · ${size(d.length)}${d.campaignId ? (d.shared ? ' · condiviso con i giocatori' : ' · solo master') : ''}</span>
          <span class="docs-buttons">
            <a class="btn sm" href="?doc=${encodeURIComponent(d.id)}">${d.canEdit ? 'Apri' : 'Leggi'}</a>
            ${!d.campaignId && d.canEdit ? `<button type="button" class="sm" data-doc-action="delete" data-id="${esc(d.id)}" data-title="${esc(d.title)}">Elimina</button>` : ''}
          </span>
        </li>`).join('')}</ul>`).join('');
    body.innerHTML = `${current}${browser}${actions}${rows || '<p class="hint">Nessun documento salvato su RealmForge.</p>'}
      <p class="hint">I documenti di una campagna si creano e si condividono con i giocatori dalla scheda "Manuale" della campagna.</p>`;
  }

  async #onClick(e) {
    if (e.target === this.dialog) return this.dialog.close();
    const btn = e.target.closest('[data-doc-action]');
    if (!btn) return;
    const { docAction, id, title } = btn.dataset;
    btn.disabled = true;
    try {
      if (docAction === 'close') return this.dialog.close();
      if (docAction === 'upload' || docAction === 'new') {
        const content = docAction === 'upload' ? this.store.toJSON() : undefined;
        const response = await api('POST', 'api/lore', { title: docAction === 'new' ? 'Nuovo documento' : null, content });
        if (!response.ok) {
          alert(response.status === 413 ? 'Il documento è troppo grande per essere salvato (massimo 20 MB).'
            : `RealmForge non ha salvato il documento (${(await response.json().catch(() => null))?.title ?? response.status}).`);
          return;
        }
        const created = await response.json();
        location.href = `?doc=${encodeURIComponent(created.id)}`;
        return;
      }
      if (docAction === 'delete' && confirm(`Eliminare definitivamente "${title}" da RealmForge? Non si può annullare.`)) {
        const response = await api('DELETE', `api/lore/${encodeURIComponent(id)}`);
        if (!response.ok) { alert(`Eliminazione non riuscita (${response.status}).`); return; }
        if (id === this.source?.meta?.id) { location.href = './'; return; }
        await this.open();
      }
    } finally {
      btn.disabled = false;
    }
  }
}
