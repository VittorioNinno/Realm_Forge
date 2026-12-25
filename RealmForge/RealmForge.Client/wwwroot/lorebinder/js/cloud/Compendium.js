/*
 * The "Dal compendio" dialog of Lorebinder: monsters and NPCs of RealmForge turned into the fields of a block.
 */
import { api } from './api.js';
import { esc } from '../utils/format.js';

const LANG_IT = 2;

// "***Morso.*** Attacco con arma..." (one paragraph per entry) -> "**Morso:** Attacco con arma..." (one line per entry)
function entries(markdown, prefix = '') {
  return String(markdown ?? '')
    .split(/\n\s*\n/)
    .map((p) => p.replace(/\s*\n\s*/g, ' ').trim())
    .filter(Boolean)
    .map((p) => {
      const m = p.match(/^\*{2,3}(.+?)\.?\*{2,3}\.?\s*(.*)$/);
      return m ? `**${prefix}${m[1].replace(/\.$/, '')}:** ${m[2]}` : (prefix ? `**${prefix.replace(/ — $/, '')}:** ${p}` : p);
    })
    .join('\n');
}

const paragraphs = (markdown) => String(markdown ?? '').split(/\n\s*\n/).map((p) => p.replace(/\s*\n\s*/g, ' ').trim()).filter(Boolean).join('\n');

const crLabel = (cr) => ({ 0.125: '1/8', 0.25: '1/4', 0.5: '1/2' }[cr] ?? String(cr));

/** Fields of the "Mostro / Statistiche" block, from a statblock of the compendium. */
export function monsterFields(m) {
  const t = m.text ?? {};
  const extra = [
    entries(t.bonusActions, 'Azione bonus — '),
    entries(t.reactions, 'Reazione — '),
    entries(t.legendaryActions, 'Leggendaria — '),
  ].filter(Boolean).join('\n');
  return {
    nome: t.name ?? '',
    tipo: t.subtitle ?? '',
    ca: t.armorClass || String(m.armorClass ?? ''),
    pf: m.hitDice ? `${m.hitPoints} (${m.hitDice})` : String(m.hitPoints ?? ''),
    vel: t.speed ?? '',
    car: (m.abilities ?? []).join(','),
    abil: [t.savingThrows ? `Tiri salvezza ${t.savingThrows}` : '', t.skills].filter(Boolean).join('; '),
    sensi: t.senses ?? '',
    ling: t.languages ?? '',
    sfida: `${crLabel(m.challengeRating)} (${(m.xp ?? 0).toLocaleString('it-IT')} PE) | Bonus Competenza: +${m.proficiencyBonus ?? 2}`,
    tratti: entries(t.traits),
    azioni: [entries(t.actions), extra].filter(Boolean).join('\n'),
  };
}

/** Fields of the "PNG" block, from an NPC of the compendium (its statistics stay on its sheet in RealmForge). */
export function npcFields(m) {
  const t = m.text ?? {};
  const fields = {
    nome: t.name ?? '',
    razza: t.ancestry || '',
    ruolo: [t.role, t.location ? `a ${t.location}` : '', t.faction ? `(${t.faction})` : ''].filter(Boolean).join(' ') || t.subtitle || '',
    aspetto: [paragraphs(t.appearance), t.equipment ? `Equipaggiamento: ${t.equipment}` : ''].filter(Boolean).join('\n'),
    segni: paragraphs(t.gear),
    psi: [paragraphs(t.personality), paragraphs(t.reaction), paragraphs(t.tactics)].filter(Boolean).join('\n'),
    arg: paragraphs(t.goal),
    segr: [paragraphs(t.secrets), paragraphs(t.leverage), t.coins ? `Monete: ${t.coins}` : ''].filter(Boolean).join('\n'),
  };
  if (m.portrait) fields.img = m.portrait;
  if (!fields.psi && t.description) fields.psi = paragraphs(t.description);
  return fields;
}

/**
 * The "Dal compendio" dialog: it searches a monster or an NPC among those of RealmForge (the Base statblocks and the
 * Homebrew the account sees) and copies its data into the block. The block stays editable: it is a copy, not a link.
 */
export class Compendium {
  constructor(store, onFilled) {
    this.store = store;
    this.onFilled = onFilled;
    this.dialog = document.getElementById('compendium-dialog');
    this.lists = {};
    this.target = null;
    this.dialog.addEventListener('click', (e) => this.#onClick(e));
    this.dialog.addEventListener('input', (e) => { if (e.target.matches('[data-comp-search]')) this.#renderList(); });
  }

  /** Opens the search for block s/b: kind 'monster' or 'npc'. */
  async open(s, b, kind) {
    this.target = { s, b, kind };
    const title = kind === 'npc' ? 'PNG dal compendio' : 'Mostro dal compendio';
    this.dialog.querySelector('.docs-head h2').textContent = title;
    this.dialog.querySelector('.docs-body').innerHTML = `
      <input type="text" class="comp-search" data-comp-search data-test="lore-comp-search" placeholder="Cerca per nome…" autocomplete="off">
      <p class="hint comp-hint">Caricamento…</p>
      <ul class="docs-list comp-list" data-test="lore-comp-list"></ul>`;
    if (!this.dialog.open) this.dialog.showModal();
    this.dialog.querySelector('[data-comp-search]').focus();
    if (!this.lists[kind]) {
      try {
        const response = await api('GET', `api/monsters?lang=${LANG_IT}&npc=${kind === 'npc'}`);
        if (!response.ok) throw new Error(String(response.status));
        this.lists[kind] = await response.json();
      } catch {
        this.dialog.querySelector('.comp-hint').textContent = 'RealmForge non risponde: riprova fra poco.';
        return;
      }
    }
    this.#renderList();
  }

  #renderList() {
    const list = this.lists[this.target?.kind];
    if (!list) return;
    const query = (this.dialog.querySelector('[data-comp-search]')?.value ?? '').trim().toLowerCase();
    const hits = list.filter((m) => !query || m.name.toLowerCase().includes(query) || (m.alias ?? '').toLowerCase().includes(query));
    const shown = hits.slice(0, 60);
    this.dialog.querySelector('.comp-hint').textContent = hits.length === 0
      ? 'Nessun risultato.'
      : hits.length > shown.length ? `${hits.length} risultati: scrivi qualche lettera in più per restringere.` : `${hits.length} risultati`;
    this.dialog.querySelector('.comp-list').innerHTML = shown.map((m) => `
      <li data-test="lore-comp-hit">
        <span class="docs-title">${esc(m.name)}</span>
        <span class="docs-meta">${esc(m.role || m.subtitle)}${m.isNpc ? '' : ` · GS ${esc(crLabel(m.challengeRating))}`}${m.ruleset === 2 ? ' · 2024' : ' · 2014'}${m.isOfficialSRD ? '' : ' · Homebrew'}</span>
        <span class="docs-buttons"><button type="button" class="sm" data-comp-pick="${esc(m.id)}">Usa</button></span>
      </li>`).join('');
  }

  async #onClick(e) {
    if (e.target === this.dialog || e.target.closest('[data-doc-action=close]')) return this.dialog.close();
    const btn = e.target.closest('[data-comp-pick]');
    if (!btn || !this.target) return;
    btn.disabled = true;
    try {
      const response = await api('GET', `api/monsters/${encodeURIComponent(btn.dataset.compPick)}?lang=${LANG_IT}`);
      if (!response.ok) { alert(`Scheda non disponibile (${response.status}).`); return; }
      const detail = await response.json();
      const { s, b, kind } = this.target;
      const fields = kind === 'npc' ? npcFields(detail) : monsterFields(detail);
      const block = this.store.doc.sections[s]?.blocks[b];
      if (!block) return;
      const filled = Object.keys(fields).some((k) => String(block.data[k] ?? '').trim());
      if (filled && !confirm(`Sostituire i campi del blocco con quelli di "${fields.nome}"?`)) return;
      for (const [key, value] of Object.entries(fields)) this.store.setField(s, b, key, value);
      this.dialog.close();
      this.onFilled?.();
    } finally {
      btn.disabled = false;
    }
  }
}
