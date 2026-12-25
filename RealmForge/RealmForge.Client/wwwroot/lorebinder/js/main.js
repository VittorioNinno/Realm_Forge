/*
 * Start of Lorebinder: the document is loaded from RealmForge (?doc=<id>) or from this browser, and the editor, the
 * preview, the toolbar and the RealmForge dialogs are wired to it.
 */
import { Store } from './core/Store.js';
import { DocumentRenderer } from './render/DocumentRenderer.js';
import { Preview } from './ui/Preview.js';
import { Editor } from './ui/Editor.js';
import { Toolbar } from './ui/Toolbar.js';
import { cloudSource } from './cloud/cloudSource.js';
import { CloudStatus, Documents } from './cloud/Documents.js';
import { Compendium } from './cloud/Compendium.js';

// ?doc=<id>: a document saved on RealmForge; without it, the one of this browser
const docId = new URLSearchParams(location.search).get('doc');
const status = new CloudStatus(document.getElementById('cloud-status'));
const source = docId ? cloudSource(docId, status) : null;
const store = new Store(undefined, source);
new Documents(store, source);

let loaded = true;
if (source) {
  try {
    await store.load();
  } catch (e) {
    loaded = false;
    const reason = e.status === 401 ? 'Accedi a RealmForge per aprirlo.'
      : e.status === 404 ? 'Non esiste più oppure non è condiviso con te.'
        : 'RealmForge non risponde: riprova fra poco.';
    document.body.classList.add('read-only', 'show-preview');
    document.getElementById('document').innerHTML = `<div class="load-error" data-test="lore-error">
      <p><strong>Il documento non si può aprire.</strong> ${reason}</p>
      <p><a class="btn" href="./">Apri il documento di questo browser</a> ${e.status === 401 ? '<a class="btn primary" href="/account">Accedi</a>' : ''}</p></div>`;
  }
} else {
  await store.load();
  status.set('local');
}

if (loaded) {
  const readOnly = Boolean(source && !source.meta?.canEdit);
  if (readOnly) document.body.classList.add('read-only', 'show-preview');
  const preview = new Preview(document.getElementById('document'), new DocumentRenderer());
  let editor = null;
  const compendium = new Compendium(store, () => editor?.render());
  editor = new Editor(document.getElementById('editor'), store, { preview: document.querySelector('.preview-pane'), compendium });
  new Toolbar(store);

  store.subscribe((doc) => preview.render(doc));
  try {
    if (!readOnly) editor.render();
    preview.render(store.doc);
  } catch (e) {
    // A saved document that cannot be shown: no blank page, a backup and a restore are offered instead
    const root = document.getElementById('editor');
    root.innerHTML = `<p class="hint"><strong>Il documento salvato non può essere mostrato</strong> (${e.message}).
      Prova prima a ricaricare la pagina con Ctrl+F5; se il problema resta, scarica il backup e ripristina l'esempio.</p>
      <button type="button" id="rescue-backup">Scarica backup JSON</button>
      <button type="button" id="rescue-reset">Ripristina l'esempio</button>`;
    document.getElementById('rescue-backup').onclick = () => document.getElementById('btn-export').click();
    document.getElementById('rescue-reset').onclick = () => store.reset();
  }
}
