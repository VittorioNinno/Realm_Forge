import { esc, bullets } from '../utils/format.js';
import { NESTED } from '../data/blockTypes.js';
import { renderers, subBlock } from './renderers.js';

/** Adds to the first element the anchor the editor uses to keep the list and the preview in step. */
const anchor = (html, id) => (id ? html.replace(/^(\s*<[a-z][a-z0-9]*)/i, `$1 data-anchor="${esc(id)}"`) : html);

const DEFAULT_TITLES = {
  vie: 'Vie d’Accesso & Snodi Stradali',
  fazione: 'Equilibri di Potere & Fazioni Locali',
  area: 'Aree, Settori & PNG Residenti',
};

/**
 * Turns the document (JSON) into HTML laid out like the reference manual (Sol-Aeterna.html):
 * each section is a "level-wrapper", each Luogo a "poi-card" holding sub-blocks
 * (ways in, lists, factions, areas) in which NPCs, items and statistics nest.
 */
export class DocumentRenderer {
  render(doc) {
    let html = doc.title || doc.subtitle
      ? `<header class="cover"><h1>${esc(doc.title)}</h1>${doc.subtitle ? `<p>${esc(doc.subtitle)}</p>` : ''}</header>`
      : '';
    if (doc.toc && doc.sections.length) html += this.#toc(doc.sections);
    return html + doc.sections.map((s) => this.#section(s)).join('');
  }

  #toc(sections) {
    return '<nav class="toc"><h3>Indice</h3>'
      + sections.map((s, i) => `<div>${i + 1}. ${esc(s.title)}</div>`).join('') + '</nav>';
  }

  #section(section) {
    let html = `<div class="level-wrapper" data-anchor="${esc(section.id ?? '')}">${section.title ? `<h2 class="level-title">${esc(section.title)}</h2>` : ''}`;
    let card = null;      // data of the open Luogo
    let sub = null;       // type of the open sub-block: 'vie' | 'elenco' | 'fazione' | 'area' | 'aree'
    let area = false;     // the sub-area container is open
    let counter = 0;

    const closeArea = () => { if (area) { html += '</div>'; area = false; } };
    const closeSub = () => { closeArea(); if (sub) { html += '</div>'; sub = null; } };
    const closeCard = () => { closeSub(); if (card) { html += '</div>'; card = null; } };
    const openSub = (kind, title, body, id) => { closeSub(); html += anchor(subBlock(title, body), id); sub = kind; };

    for (const block of section.blocks) {
      const d = block.data ?? {};
      const type = block.type;
      const id = block.id;

      if (type === 'luogo') {
        closeCard();
        const n = String(d.num ?? '').trim();
        const number = n === '-' ? '' : n || String(++counter);
        html += anchor(renderers.luogo(d, { number }), id);
        card = d;
        if (d.vie) openSub('vie', d.titVie || DEFAULT_TITLES.vie, bullets(d.vie));
        if (d.aree) openSub('aree', d.titAree || DEFAULT_TITLES.area, bullets(d.aree));
        continue;
      }

      if (!NESTED.has(type)) { closeCard(); html += anchor(renderers[type]?.(d) ?? '', id); continue; }

      if (card) {
        if (type === 'elenco') { openSub('elenco', d.titolo || 'Elenco', renderers.elenco(d), id); continue; }
        if (type === 'fazione' && sub !== 'fazione') openSub('fazione', card.titFazioni || DEFAULT_TITLES.fazione, '');
        if (type === 'area') {
          if (sub !== 'area') openSub('area', card.titAree || DEFAULT_TITLES.area, '');
          closeArea();
          html += anchor(renderers.area(d), id);
          area = true;
          continue;
        }
      } else if (type === 'area') {
        html += anchor(renderers.area(d), id) + '</div>';
        continue;
      } else if (type === 'elenco') {
        html += anchor(subBlock(d.titolo || 'Elenco', renderers.elenco(d)), id) + '</div>';
        continue;
      }
      html += anchor(renderers[type]?.(d) ?? '', id);
    }
    closeCard();
    return html + '</div>';
  }
}
