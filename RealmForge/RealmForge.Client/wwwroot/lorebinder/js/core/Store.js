import { SAMPLE } from '../data/sample.js';
import { uid } from '../utils/format.js';
import { storage } from './storage.js';

const move = (arr, i, d) => {
  const j = i + d;
  if (j < 0 || j >= arr.length) return;
  [arr[i], arr[j]] = [arr[j], arr[i]];
};

/** The default source: the document saved in this browser (IndexedDB, see storage.js). */
const browserSource = (key) => ({
  local: true,
  delay: 400,
  read: () => storage.read(key),
  write: (text) => storage.write(key, text),
});

/**
 * State of the document and automatic saving: in the browser or, with a RealmForge source (cloud/cloudSource.js),
 * on the account. The listeners receive (doc, structural).
 * It is loaded with `await store.load()` before use.
 */
export class Store {
  constructor(key = 'lore-pdf-generator:v1', source = null) {
    this.key = key;
    this.source = source ?? browserSource(key);
    this.listeners = new Set();
    this.doc = Store.normalize(structuredClone(SAMPLE));
    this.saveTimer = null;
    // saves at once when the tab is hidden or closed
    document.addEventListener('visibilitychange', () => { if (document.hidden) this.flush(); });
    window.addEventListener('pagehide', () => this.flush());
  }

  subscribe(fn) { this.listeners.add(fn); return () => this.listeners.delete(fn); }

  async load() {
    if (!this.source.local) {
      // a RealmForge document: a read error is shown, never replaced with the sample
      this.doc = Store.normalize(JSON.parse(await this.source.read()));
      this.source.loaded?.(JSON.stringify(this.doc)); // as it is, it need not be saved again
      return this.doc;
    }
    storage.persist();
    try {
      const raw = await this.source.read();
      if (raw) {
        this.doc = Store.normalize(JSON.parse(raw));
        await this.flush(); // moves an old save from localStorage to IndexedDB
      }
    } catch { /* corrupted data: back to the sample */ }
    return this.doc;
  }

  /** Saves at once (cancelling the delayed save). */
  async flush() {
    clearTimeout(this.saveTimer);
    this.saveTimer = null;
    const ok = await this.source.write(JSON.stringify(this.doc));
    if (!ok && !this.warned && this.source.local) {
      this.warned = true;
      alert('Il browser non riesce a salvare il documento (spazio su disco esaurito o salvataggio disattivato). '
        + 'Usa "Esporta JSON" per non perdere il lavoro.');
    }
    return ok;
  }

  #emit(structural) {
    // the save is delayed: writing a few MB at every key pressed would slow the editor down
    clearTimeout(this.saveTimer);
    this.saveTimer = setTimeout(() => this.flush(), this.source.delay ?? 400);
    this.listeners.forEach((fn) => fn(this.doc, structural));
  }

  static normalize(doc) {
    doc.title ??= ''; doc.subtitle ??= ''; doc.toc ??= true; doc.sections ??= [];
    doc.sections.forEach((s) => {
      s.id ??= uid(); s.title ??= ''; s.blocks ??= [];
      s.blocks.forEach((b) => { b.id ??= uid(); b.data ??= {}; b.open ??= false; });
    });
    return doc;
  }

  // --- metadata and fields (not structural: the editor is not redrawn) ---
  setMeta(key, value) { this.doc[key] = value; this.#emit(false); }
  setSectionTitle(s, value) { this.doc.sections[s].title = value; this.#emit(false); }
  setField(s, b, key, value) { this.doc.sections[s].blocks[b].data[key] = value; this.#emit(false); }

  // --- structure ---
  addSection() { this.doc.sections.push({ id: uid(), title: 'Nuova sezione', blocks: [] }); this.#emit(true); }
  removeSection(s) { this.doc.sections.splice(s, 1); this.#emit(true); }
  moveSection(s, d) { move(this.doc.sections, s, d); this.#emit(true); }
  addBlock(s, type) { this.doc.sections[s].blocks.push({ id: uid(), type, open: true, data: {} }); this.#emit(true); }
  removeBlock(s, b) { this.doc.sections[s].blocks.splice(b, 1); this.#emit(true); }
  moveBlock(s, b, d) { move(this.doc.sections[s].blocks, b, d); this.#emit(true); }
  toggleBlock(s, b) { const x = this.doc.sections[s].blocks[b]; x.open = !x.open; this.#emit(true); }
  duplicateBlock(s, b) {
    const blocks = this.doc.sections[s].blocks;
    const copy = structuredClone(blocks[b]);
    copy.id = uid();
    blocks.splice(b + 1, 0, copy);
    this.#emit(true);
  }

  // --- whole document ---
  replace(doc) { this.doc = Store.normalize(doc); this.#emit(true); }
  reset() { this.replace(structuredClone(SAMPLE)); }
  blank() { this.replace({ title: 'Nuovo documento', subtitle: '', toc: true, sections: [] }); }
  toJSON() { return JSON.stringify(this.doc, null, 2); }
}
