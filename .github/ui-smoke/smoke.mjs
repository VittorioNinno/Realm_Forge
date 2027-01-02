// UI smoke test: drives the real Blazor client in headless Chromium.
import { chromium } from 'playwright';
import { readFileSync, mkdirSync, copyFileSync } from 'node:fs';

// A .zip of text files, stored without compression (the vault uploaded in the smoke run)
function storedZip(files) {
  const table = Array.from({ length: 256 }, (_, n) => { let c = n; for (let k = 0; k < 8; k++) c = c & 1 ? 0xedb88320 ^ (c >>> 1) : c >>> 1; return c >>> 0; });
  const crc = (buf) => { let c = 0xffffffff; for (const b of buf) c = table[(c ^ b) & 0xff] ^ (c >>> 8); return (c ^ 0xffffffff) >>> 0; };
  const locals = [], centrals = [];
  let offset = 0;
  for (const [name, text] of Object.entries(files)) {
    const nameBuf = Buffer.from(name, 'utf8'), data = Buffer.from(text, 'utf8'), sum = crc(data);
    const local = Buffer.alloc(30);
    local.writeUInt32LE(0x04034b50, 0); local.writeUInt16LE(20, 4); local.writeUInt16LE(0x0800, 6);
    local.writeUInt32LE(sum, 14); local.writeUInt32LE(data.length, 18); local.writeUInt32LE(data.length, 22); local.writeUInt16LE(nameBuf.length, 26);
    const central = Buffer.alloc(46);
    central.writeUInt32LE(0x02014b50, 0); central.writeUInt16LE(20, 4); central.writeUInt16LE(20, 6); central.writeUInt16LE(0x0800, 8);
    central.writeUInt32LE(sum, 16); central.writeUInt32LE(data.length, 20); central.writeUInt32LE(data.length, 24); central.writeUInt16LE(nameBuf.length, 28);
    central.writeUInt32LE(offset, 42);
    locals.push(local, nameBuf, data);
    centrals.push(central, nameBuf);
    offset += 30 + nameBuf.length + data.length;
  }
  const dir = Buffer.concat(centrals), end = Buffer.alloc(22);
  const count = Object.keys(files).length;
  end.writeUInt32LE(0x06054b50, 0); end.writeUInt16LE(count, 8); end.writeUInt16LE(count, 10); end.writeUInt32LE(dir.length, 12); end.writeUInt32LE(offset, 16);
  return Buffer.concat([...locals, dir, end]);
}

// Screenshots of the screens changed most often, kept as a CI artifact for a visual review
mkdirSync('shots', { recursive: true });
const shot = async (page, name, selector) => {
  try {
    const target = selector ? page.locator(selector).first() : page;
    // A short wait: a screenshot of something not on the page is skipped, not waited for (30 s each)
    await target.screenshot({ path: `shots/${name}.png`, timeout: 3000, ...(selector ? {} : { fullPage: false }) });
  } catch { /* a missing screenshot never fails the test */ }
};

//	A campaign page opened afresh: if the app does not come up (a boot left halfway by the browser), one reload
const openCampaign = async (p, url) => {
  await p.goto(url);
  const title = p.locator('[data-test=campaign-title]');
  if (await title.waitFor({ timeout: 20000 }).then(() => true, () => false)) return;
  await p.reload();
  await title.waitFor({ timeout: 30000 });
};

const base = 'http://localhost:5227';
const email = `ui${Date.now()}@example.com`;
// Throwaway credential generated per run: upper + lower + digit + symbol, as Identity requires
const throwawayCredential = ['Rf', crypto.randomUUID(), 'A!'].join('-');
const results = [];
// Elements wider than the window (phone audits): wide tables may scroll inside their own box
const overflowOf = async (target, label) => target.evaluate((label) => {
  const width = document.documentElement.clientWidth;
  const scrolls = (el) => { for (let p = el.parentElement; p; p = p.parentElement) { const o = getComputedStyle(p).overflowX; if (o === 'auto' || o === 'scroll' || o === 'hidden') return true; } return false; };
  const out = [];
  for (const el of document.querySelectorAll('body *')) {
    const r = el.getBoundingClientRect();
    if (r.width === 0 || r.height === 0 || getComputedStyle(el).position === 'fixed') continue;
    if ((r.right > width + 1 || r.left < -1) && !scrolls(el)) out.push(`${el.tagName.toLowerCase()}.${[...el.classList].slice(0, 2).join('.')}(${Math.round(r.left)}..${Math.round(r.right)})`);
  }
  const page = document.documentElement.scrollWidth > width + 1 ? `page ${document.documentElement.scrollWidth}px` : '';
  return page || out.length ? [label, page, ...[...new Set(out)].slice(0, 6)].filter(Boolean).join(' ') : null;
}, label);
//	How long each check took (from the previous one): the slowest are listed at the end, to see where the time goes
const started = Date.now();
let lastOkAt = started;
const durations = [];
//	The UI job runs in parallel parts (SHARD=compendium | account | play); without SHARD every check runs, one after the other
const SHARD = process.env.SHARD ?? 'all';
const part = (name) => SHARD === 'all' || SHARD === name;

const ok = (name) => {
  results.push(`OK ${name}`);
  const now = Date.now();
  durations.push([now - lastOkAt, name]);
  lastOkAt = now;
};

// The guided tour of the whole site, started from the Home: walks every step (each lit element inside the window, the
// card inside the window, no sideways scroll of the page), through the pages it opens, to the last button.
// Returns what was seen; `problems` lists what failed to show
const walkSiteTour = async (pg) => {
  await pg.goto(`${base}/`);
  const start = pg.locator('[data-test=site-tour-start]');
  await start.waitFor({ timeout: 60000 });
  await start.click();
  const seen = [];
  const problems = [];
  let total = 0;
  for (let i = 0; i < 80; i++) {
    const ready = pg.locator('[data-test=tour-next]:not([disabled]), [data-test=tour-final]:not([disabled])').first();
    await ready.waitFor({ timeout: 30000 });
    // The lit element shows a moment after the page it lives on has loaded
    await pg.locator('.rf-tour-spot').first().waitFor({ timeout: 12000 }).catch(() => { });
    const info = await pg.evaluate(() => {
      const vw = document.documentElement.clientWidth, vh = document.documentElement.clientHeight;
      const spot = document.querySelector('.rf-tour-spot')?.getBoundingClientRect();
      const card = document.querySelector('[data-test=tour-card]')?.getBoundingClientRect();
      return {
        title: document.querySelector('[data-test=tour-title]')?.innerText.trim() ?? '',
        // The marks of the source text never reach the screen: ** around the names of controls, no backticks
        marks: /\*\*|`/.test(document.querySelector('[data-test=tour-card]')?.innerText ?? ''),
        step: document.querySelector('.rf-tour-progress .rf-ov-kicker')?.innerText.trim() ?? '',
        path: location.pathname,
        spot: !!spot && spot.width > 0,
        spotOut: !!spot && (spot.left < -0.5 || spot.top < -0.5 || spot.right > vw + 0.5 || spot.bottom > vh + 0.5),
        cardOut: !card || card.left < -0.5 || card.top < -0.5 || card.right > vw + 0.5 || card.bottom > vh + 0.5,
        wide: document.documentElement.scrollWidth > vw + 1
      };
    });
    // A page still settling (a panel sliding in) can be wider for a moment: look again before blaming it, and say who sticks out
    const widest = () => pg.evaluate(() => {
      const vw = document.documentElement.clientWidth;
      if (document.documentElement.scrollWidth <= vw + 1) return '';
      return [...document.querySelectorAll('body *')].filter(e => e.getBoundingClientRect().width > 0 && e.getBoundingClientRect().right > vw + 1)
        .slice(0, 3).map(e => `${e.tagName.toLowerCase()}.${String(e.className).slice(0, 40)} to ${Math.round(e.getBoundingClientRect().right)} of ${vw}`).join(', ') || `scrollWidth ${document.documentElement.scrollWidth} of ${vw}`;
    });
    let wideBy = '';
    if (info.wide) {
      await pg.waitForTimeout(800);
      wideBy = await widest();
      info.wide = !!wideBy;
    }
    seen.push(info);
    const label = `${info.step} "${info.title}" at ${info.path}`;
    if (!info.title || /^[a-z-]+$/.test(info.title)) problems.push(`no text: ${label}`);
    if (!info.spot) problems.push(`no lit element: ${label}`);
    if (info.marks) problems.push(`formatting marks shown: ${label}`);
    if (info.spotOut) problems.push(`light outside the window: ${label}`);
    if (info.cardOut) problems.push(`card outside the window: ${label}`);
    if (info.wide) problems.push(`page wider than the window: ${label} (${wideBy})`);
    total = Number(/(\d+)\D*$/.exec(info.step)?.[1] ?? 0);
    if (await pg.locator('[data-test=tour-final]').count()) break;
    await pg.locator('[data-test=tour-next]').click();
    await pg.waitForTimeout(200);
  }
  return { seen, problems, total };
};
const characterAudits = [];
const phoneWide = [];

// WebGL by software (SwiftShader): the 3D dice are drawn in the headless browser too
const browser = await chromium.launch({ args: ['--enable-unsafe-swiftshader', '--use-angle=swiftshader'] });
// Explicit context: the e-mail confirmation test opens a second tab in the same browser session
const context = await browser.newContext();
const page = await context.newPage();
// The browser can lose the window size it was given and show a page at its own (800 px): the pages would then switch
// to their narrow layout halfway through a check. After every navigation the size is compared and, if lost, set again
const keepSize = async () => {
  const wanted = page.viewportSize();
  const width = await page.evaluate(() => window.innerWidth).catch(() => wanted?.width);
  if (!wanted || width === wanted.width) return;
  results.push(`INFO window size lost at ${new URL(page.url()).pathname}: ${width} px instead of ${wanted.width}, set again`);
  // The same size twice is skipped by Playwright: one pixel less first
  await page.setViewportSize({ width: wanted.width - 1, height: wanted.height });
  await page.setViewportSize(wanted);
};
for (const name of ['goto', 'reload']) {
  const move = page[name].bind(page);
  page[name] = async (...args) => {
    const answer = await move(...args);
    await keepSize();
    return answer;
  };
}
const consoleErrors = [];
// A resource that failed is reported by its address (from the responses below), not by the browser's generic line
page.on('console', (m) => {
  if ((m.type() === 'error' || m.type() === 'warning') && !m.text().startsWith('Failed to load resource')) consoleErrors.push(m.text());
});
const authCalls = [];
const failedResponses = new Map();
// The API calls still waiting for an answer, and when they left: a page stuck loading names the call it waits for
const pending = new Map();
page.on('request', (r) => { if (r.url().includes('/api/')) pending.set(r, Date.now()); });
page.on('requestfinished', (r) => pending.delete(r));
page.on('requestfailed', (r) => pending.delete(r));
// The last requests of the page with their times since the last navigation (the app's files too): a page that takes
// long to load tells whether it waited for its files, the sign-in or the API
const timeline = [];
let navigatedAt = Date.now();
page.on('framenavigated', (f) => { if (f === page.mainFrame()) navigatedAt = Date.now(); });
const timed = new Map();
page.on('request', (r) => {
  const at = Date.now();
  timed.set(r, at);
  timeline.push({ r, line: () => `${((at - navigatedAt) / 1000).toFixed(1)}s ${r.method()} ${new URL(r.url()).pathname.slice(0, 60)}` });
  if (timeline.length > 60) timeline.shift();
});
const settle = (r, how) => { const e = timeline.find((x) => x.r === r); if (e) { const took = Date.now() - timed.get(r); const before = e.line; e.line = () => `${before()} → ${how} in ${(took / 1000).toFixed(1)}s`; } timed.delete(r); };
page.on('requestfinished', async (r) => settle(r, String((await r.response().catch(() => null))?.status() ?? 'done')));
page.on('requestfailed', (r) => settle(r, `failed (${r.failure()?.errorText ?? '?'})`));
const lastRequests = (n) => timeline.slice(-n).map((e) => e.line()).join(' | ');

page.on('response', (r) => {
  if (r.url().includes('/api/auth/')) authCalls.push(`${r.request().method()} ${new URL(r.url()).pathname} -> ${r.status()}`);
  if (r.status() >= 400) {
    const key = `${r.status()} ${r.request().method()} ${new URL(r.url()).pathname.replace(/[0-9a-f]{8}-[0-9a-f-]{27}/gi, '{id}')}`;
    failedResponses.set(key, (failedResponses.get(key) ?? 0) + 1);
  }
});

try {
  await page.goto(`${base}/feats`);
  await page.getByText('Accedi per forgiare').first().waitFor({ timeout: 120000 });
  ok('anonymous user sees "Accedi per forgiare"');

  await page.locator('[data-test=feat-group]').first().waitFor({ timeout: 30000 });
  await shot(page, 'feats-groups', 'main');
  await page.locator('[data-test=feat-expand-all]').click();
  await page.getByText('Allerta').first().waitFor({ timeout: 30000 });
  ok('feats list loaded from the API, grouped by category');

  //	Used by both parts (the spells here, the monsters later)
  const pickOption = async (filter, label) => {
    await page.locator(`[data-test=${filter}] .rf-custom-select-trigger`).click();
    await page.locator(`[data-test=${filter}] .rf-custom-select-option`, { hasText: label }).first().click();
  };

  // ===== Part "compendium": the reference pages, read by a visitor =====
  if (part('compendium')) {

  // Blazor boot UI: the error bar stays hidden when nothing failed, the loading ring is a styled ring (not a black disc)
  const bootUi = await page.evaluate(() => {
    const bar = getComputedStyle(document.getElementById('blazor-error-ui')).display;
    const svg = document.createElementNS('http://www.w3.org/2000/svg', 'svg');
    svg.setAttribute('class', 'loading-progress');
    const circle = document.createElementNS('http://www.w3.org/2000/svg', 'circle');
    svg.appendChild(circle);
    document.body.appendChild(svg);
    const fill = getComputedStyle(circle).fill;
    svg.remove();
    return { bar, fill };
  });
  if (bootUi.bar !== 'none') throw new Error(`blazor-error-ui visible without an error (display: ${bootUi.bar})`);
  if (bootUi.fill !== 'none') throw new Error(`loading ring filled (fill: ${bootUi.fill})`);
  ok('boot UI: error bar hidden, loading ring unfilled');

  // Card previews are plain text: no Markdown marks, list dashes or table pipes
  const cardTexts = await page.locator('.rf-card').allInnerTexts();
  const marked = cardTexts.filter((t) => /\*\*|(^|\n)- |\|/.test(t));
  if (marked.length) throw new Error(`Markdown marks in ${marked.length} card previews: ${marked[0].replace(/\s+/g, ' ').slice(0, 160)}`);
  ok(`feat cards show plain-text previews (${cardTexts.length} cards)`);

  // Navigation: reference pages live in the collapsible "Compendio" group, opened on compendium routes
  const compendiumLinks = (await page.locator('[data-test=nav-compendium] a').allInnerTexts()).map((t) => t.trim());
  if (compendiumLinks.join(',') !== 'Specie,Background,Talenti,Incantesimi,Classi,Equipaggiamento,Oggetti magici,Mostri,PNG,Moduli di regole,Tabelle casuali') throw new Error(`unexpected compendium links: ${compendiumLinks.join(',')}`);
  // The rules glossary is a menu entry of its own, next to the compendium group
  const rulesLink = (await page.locator('[data-test=nav-rules] a').innerText()).trim();
  if (rulesLink !== 'Glossario') throw new Error(`unexpected glossary menu entry: ${rulesLink}`);

  // Brand: emblem next to the title in the sidebar, RealmForge favicon instead of the Blazor one
  await page.goto(`${base}/`);
  await page.locator('.rf-brand-icon').waitFor({ timeout: 30000 });
  const brand = await page.evaluate(async () => {
    const icon = document.querySelector('.rf-brand-icon');
    const favicon = document.querySelector('link[rel=icon]').getAttribute('href');
    const status = (await fetch(favicon)).status;
    return { loaded: icon.complete && icon.naturalWidth > 0, favicon, status, heroLogos: document.querySelectorAll('main img').length };
  });
  results.push(`INFO brand icon loaded=${brand.loaded} favicon=${brand.favicon} (${brand.status}) images in page body=${brand.heroLogos}`);
  if (!brand.loaded || brand.favicon !== 'img/favicon-32.png' || brand.status !== 200 || brand.heroLogos !== 0) throw new Error('unexpected brand icons');
  ok('emblem in the sidebar only, RealmForge favicon served');

  // Installable app: the manifest and the service worker are served
  const pwa = await page.evaluate(async () => {
    const href = document.querySelector('link[rel=manifest]')?.getAttribute('href');
    const manifest = href ? await (await fetch(href)).json() : null;
    return { name: manifest?.name, display: manifest?.display, icons: manifest?.icons?.length ?? 0, worker: (await fetch('service-worker.js')).status };
  });
  if (pwa.name !== 'RealmForge' || pwa.display !== 'standalone' || pwa.icons < 1 || pwa.worker !== 200) throw new Error(`unexpected app manifest: ${JSON.stringify(pwa)}`);
  ok('installable app: manifest and service worker served');

  // Dashboard: one card per compendium module with Base counts per edition and the visible Homebrew
  // Dashboard: welcome, one link per section (glossary first, no figures), how it works and the house rules
  await page.locator('[data-test=home-intro]').waitFor({ timeout: 30000 });
  const home = await page.evaluate(() => ({
    links: [...document.querySelectorAll('[data-test=dashboard-modules] a')].map((a) => a.getAttribute('href')),
    figures: document.querySelectorAll('[data-test=dashboard-modules] .rf-account-stat').length,
    how: document.querySelectorAll('[data-test=home-how] dt').length,
    rules: document.querySelectorAll('[data-test=home-rules] dt').length,
  }));
  results.push(`INFO dashboard: ${JSON.stringify(home)}`);
  if (home.links.join(',') !== 'rules,species,backgrounds,feats,spells,classes,equipment,magic-items,monsters,npcs' || home.figures !== 0 || home.how !== 4 || home.rules !== 5) throw new Error('unexpected dashboard');
  if (await page.locator('main a[href=account]', { hasText: 'Accedi per forgiare' }).count() !== 1) throw new Error('dashboard misses the sign-in call to action');
  ok('dashboard: welcome, links to the 8 sections without figures, how it works (4 points), house rules (5) and the sign-in call to action');
  // The card of the site guide comes before the sections; hidden, it stays hidden after a reload and a button brings it back
  const guideFirst = await page.evaluate(() => {
    const card = document.querySelector('[data-test=home-explore]'), sections = document.querySelector('[data-test=dashboard-modules]');
    return !!card && !!(card.compareDocumentPosition(sections) & Node.DOCUMENT_POSITION_FOLLOWING);
  });
  if (!guideFirst) throw new Error('the site guide does not come before the sections of the home');
  await page.locator('[data-test=home-guide-hide]').click();
  await page.locator('[data-test=home-guide-show]').waitFor();
  await page.reload();
  await page.locator('[data-test=home-guide-show]').waitFor({ timeout: 30000 });
  if (await page.locator('[data-test=home-explore]').count() !== 0) throw new Error('the site guide came back after a reload');
  await page.locator('[data-test=home-guide-show]').click();
  await page.locator('[data-test=site-tour-start]').waitFor();
  ok('home: the site guide before the sections, hidden and shown again by choice, kept after a reload');

  // Spells: 752 base spells (361 of 2014, 391 of 2024) grouped by level, edition and client-side filters, detail with the stat block
  await page.goto(`${base}/spells`);
  await page.locator('[data-test=spell-level-group]').first().waitFor({ timeout: 60000 });
  // Levels start closed and open with a filter or a search; expand/collapse all
  const closedSpells = await page.locator('[data-test=spell-card]').count();
  await page.locator('[data-test=spell-expand-all]').click();
  const openSpells = await page.locator('[data-test=spell-card]').count();
  await page.locator('[data-test=spell-collapse-all]').click();
  if (closedSpells !== 0 || openSpells !== 752) throw new Error(`spell levels do not open and close: closed=${closedSpells} open=${openSpells}`);
  ok('spells: 10 levels closed by default, expand all shows the 752 cards, collapse all closes them');
  const spellCount = async () => (await page.locator('[data-test=spell-count]').innerText()).trim();
  const waitCount = async (expected) => {
    for (let i = 0; i < 100 && (await spellCount()) !== expected; i++) await page.waitForTimeout(100);
    return spellCount();
  };
  const allSpells = await waitCount('752 incantesimi');
  // Counts of one edition: all, wizard 3rd level (and with concentration), rituals
  const editionCounts = async () => {
    const all = await spellCount();
    const groups = await page.locator('[data-test=spell-level-group]').count();
    await pickOption('spell-class', 'Mago');
    await pickOption('spell-level', '3° livello');
    const wizard3 = await spellCount();
    await page.locator('[data-test=spell-filter-concentration]').click();
    const wizard3Concentration = await spellCount();
    await page.locator('[data-test=spell-filter-concentration]').click();
    await pickOption('spell-class', 'Tutte le classi');
    await pickOption('spell-level', 'Tutti i livelli');
    await page.locator('[data-test=spell-filter-ritual]').click();
    const rituals = await spellCount();
    await page.locator('[data-test=spell-filter-ritual]').click();
    return { all, groups, wizard3, wizard3Concentration, rituals };
  };
  // Opens Fireball of the selected edition and reads its stat block
  const fireballDetail = async () => {
    await page.locator('[data-test=spell-search]').fill('palla di fuoco');
    await page.locator('[data-test=spell-card]', { hasText: 'Palla di Fuoco Ritardata' }).waitFor({ timeout: 5000 });
    await page.locator('[data-test=spell-card]').filter({ has: page.locator('.rf-card-title', { hasText: /^Palla di Fuoco$/ }) }).click();
    await page.locator('[data-test=spell-detail]').waitFor({ timeout: 15000 });
    const detail = await page.evaluate(() => ({
      subtitle: document.querySelector('[data-test=spell-subtitle]').textContent.trim(),
      stats: [...document.querySelectorAll('[data-test=spell-stats] dd')].map((d) => d.textContent.trim()),
      higher: document.querySelector('[data-test=spell-higher-levels] strong')?.textContent.trim() ?? '',
      classes: document.querySelector('[data-test=spell-classes]').textContent.replace(/\s+/g, ' ').trim(),
      source: (document.querySelector('[data-test=spell-detail]').textContent.match(/SRD 5\.\d/) ?? [''])[0],
    }));
    await page.locator('[data-test=spell-detail] button', { hasText: 'CHIUDI' }).click();
    await page.locator('[data-test=spell-search]').fill('');
    return detail;
  };

  await pickOption('spell-ruleset', '5e (2014)');
  await waitCount('361 incantesimi');
  const counts2014 = await editionCounts();
  const fireball = await fireballDetail();
  results.push(`INFO spells: all editions=${allSpells} | 2014 ${JSON.stringify(counts2014)} | fireball ${JSON.stringify(fireball)}`);
  if (allSpells !== '752 incantesimi' || JSON.stringify(counts2014) !== JSON.stringify({ all: '361 incantesimi', groups: 10, wizard3: '29 incantesimi', wizard3Concentration: '13 incantesimi', rituals: '31 incantesimi' })) throw new Error('unexpected 2014 spell counts');
  if (fireball.subtitle !== 'Invocazione di 3° livello' || fireball.stats.join(' | ') !== '1 azione | 45 metri | V, S, M (una minuscola pallina di guano di pipistrello e zolfo) | Istantanea'
    || fireball.higher.toLowerCase() !== 'ai livelli superiori' || !fireball.classes.endsWith('Mago, Stregone') || fireball.source !== 'SRD 5.1') throw new Error('unexpected Fireball detail');
  ok('spells 2014: 361 cards in 10 level groups, class/level/concentration/ritual filters, search, Fireball stat block in Italian with SRD 5.1 source');

  await pickOption('spell-ruleset', '5.5e (2024)');
  await waitCount('391 incantesimi');
  const counts2024 = await editionCounts();
  const fireball24 = await fireballDetail();
  results.push(`INFO spells 2024: ${JSON.stringify(counts2024)} | fireball ${JSON.stringify(fireball24)}`);
  if (JSON.stringify(counts2024) !== JSON.stringify({ all: '391 incantesimi', groups: 10, wizard3: '32 incantesimi', wizard3Concentration: '15 incantesimi', rituals: '31 incantesimi' })) throw new Error('unexpected 2024 spell counts');
  if (fireball24.subtitle !== 'Invocazione di 3° livello' || fireball24.stats.join(' | ') !== 'Azione | 45 metri | V, S, M (una pallina di guano di pipistrello e zolfo) | Istantanea'
    || fireball24.higher.toLowerCase() !== 'utilizzo di uno slot di livello superiore' || !fireball24.classes.endsWith('Mago, Stregone') || fireball24.source !== 'SRD 5.2') throw new Error('unexpected 2024 Fireball detail');
  await pickOption('spell-ruleset', 'Tutte le Edizioni');
  await waitCount('752 incantesimi');
  ok('spells 2024: 391 cards, edition filter, Fireball 2024 stat block in Italian with SRD 5.2 source and the 2024 "higher-level slot" heading');

  // Classes: 12 base classes per edition with their full sheet (overview, progression table, features, subclasses)
  await page.goto(`${base}/classes`);
  await page.locator('[data-test=class-card]').first().waitFor({ timeout: 60000 });
  const classCount = async (expected) => {
    for (let i = 0; i < 100 && (await page.locator('[data-test=class-count]').innerText()).trim() !== expected; i++) await page.waitForTimeout(100);
    return (await page.locator('[data-test=class-count]').innerText()).trim();
  };
  const allClasses = await classCount('24 classi');
  await page.locator('[data-test=class-caster] .rf-custom-select-trigger').click();
  await page.locator('[data-test=class-caster] .rf-custom-select-option', { hasText: 'Incantatore completo' }).first().click();
  const fullCasters = await classCount('10 classi');
  await page.locator('[data-test=class-caster] .rf-custom-select-trigger').click();
  await page.locator('[data-test=class-caster] .rf-custom-select-option').first().click();
  await classCount('24 classi');
  await pickOption('class-ruleset', '5e (2014)');
  const classes2014 = await classCount('12 classi');
  await page.locator('[data-test=class-search]').fill('mago');
  await page.locator('[data-test=class-card]', { hasText: 'Mago' }).first().click();
  await page.locator('[data-test=class-detail]').waitFor({ timeout: 15000 });
  const wizardSheet = { name: (await page.locator('[data-test=class-name]').textContent()).trim(), skills: (await page.locator('[data-test=class-skills]').textContent()).trim() };
  // 2014 starting equipment: one line per choice, options separated by "oppure"
  wizardSheet.equipment = [await page.locator('[data-test=class-equipment] li').count(), await page.locator('[data-test=class-equipment] .rf-loadout-or').count()];
  if (wizardSheet.equipment.join('/') !== '4/3') throw new Error(`unexpected wizard 2014 equipment: ${wizardSheet.equipment.join('/')}`);
  await page.locator('[data-test=class-tab-table]').click();
  wizardSheet.tableRows = await page.locator('[data-test=class-table] tbody tr').count();
  await page.locator('[data-test=class-tab-features]').click();
  wizardSheet.features = (await page.locator('[data-test=class-feature-name]').allTextContents()).map((t) => t.trim());
  await page.locator('[data-test=class-tab-subclasses]').click();
  wizardSheet.subclasses = await page.locator('[data-test=subclass-pill]').count();
  await page.locator('[data-test=subclass-pill]', { hasText: 'Necromanzia' }).click();
  wizardSheet.subclass = (await page.locator('[data-test=subclass-name]').textContent()).trim();
  wizardSheet.subclassFeatures = await page.locator('[data-test=subclass-detail] [data-test=class-feature]').count();
  results.push(`INFO classes: ${allClasses} (2014: ${classes2014}) | full casters=${fullCasters} | wizard ${JSON.stringify(wizardSheet)}`);
  if (allClasses !== '24 classi' || classes2014 !== '12 classi' || fullCasters !== '10 classi' || wizardSheet.name !== 'Mago' || wizardSheet.tableRows !== 20 || wizardSheet.features[0] !== 'Incantesimi'
    || wizardSheet.features.length !== 6 || wizardSheet.subclasses !== 8 || wizardSheet.subclass !== 'Scuola di Necromanzia' || wizardSheet.subclassFeatures !== 5) throw new Error('unexpected classes page');
  await page.locator('[data-test=class-detail] button', { hasText: 'CHIUDI' }).click();
  ok('classes: 24 base cards (12 per edition), caster and edition filters, 2014 Wizard sheet with 20-level table, 6 class features and 8 schools (Necromancy with 5 features)');

  // 2024 Wizard: 10 class features, 4 subclasses (Evoker from SRD 5.2)
  await page.locator('[data-test=class-search]').fill('');
  await pickOption('class-ruleset', '5.5e (2024)');
  const classes2024 = await classCount('12 classi');
  await page.locator('[data-test=class-search]').fill('mago');
  await page.locator('[data-test=class-card]', { hasText: 'Mago' }).first().click();
  await page.locator('[data-test=class-detail]').waitFor({ timeout: 15000 });
  const wizard24 = { name: (await page.locator('[data-test=class-name]').textContent()).trim() };
  // Starting equipment as two kits (A: 6 items, B: 55 mo), items linked to the equipment, link to the wizard spell list
  await page.locator('[data-test=class-spell-list]').waitFor({ timeout: 30000 });
  wizard24.kits = [await page.locator('[data-test=class-equipment-a] li').count(), (await page.locator('[data-test=class-equipment-b]').innerText()).replace(/\s+/g, ' ').trim()];
  wizard24.itemLinks = await page.locator('[data-test=class-equipment-a] a.rf-loadout-link').count();
  wizard24.spellList = await page.locator('[data-test=class-spell-list]').getAttribute('href');
  if (wizard24.kits[0] !== 6 || !wizard24.kits[1].endsWith('55 mo') || wizard24.itemLinks < 3 || wizard24.spellList !== 'spells?class=8&ruleset=2') throw new Error(`unexpected wizard 2024 equipment/spell list: ${JSON.stringify(wizard24)}`);
  await page.locator('[data-test=class-tab-table]').click();
  wizard24.tableRows = await page.locator('[data-test=class-table] tbody tr').count();
  await page.locator('[data-test=class-tab-features]').click();
  wizard24.features = (await page.locator('[data-test=class-feature-name]').allTextContents()).map((t) => t.trim());
  await page.locator('[data-test=class-tab-subclasses]').click();
  wizard24.subclasses = await page.locator('[data-test=subclass-pill]').count();
  await page.locator('[data-test=subclass-pill]', { hasText: 'Invocatore' }).click();
  wizard24.subclass = (await page.locator('[data-test=subclass-name]').textContent()).trim();
  wizard24.subclassFeatures = await page.locator('[data-test=subclass-detail] [data-test=class-feature]').count();
  results.push(`INFO classes 2024: ${classes2024} | wizard ${JSON.stringify(wizard24)}`);
  if (classes2024 !== '12 classi' || wizard24.name !== 'Mago' || wizard24.tableRows !== 20 || wizard24.features[0] !== 'Incantesimi' || wizard24.features.length !== 10
    || wizard24.subclasses !== 4 || wizard24.subclass !== 'Invocatore' || wizard24.subclassFeatures !== 5) throw new Error('unexpected 2024 classes page');
  await page.locator('[data-test=class-detail] button', { hasText: 'CHIUDI' }).click();
  ok('classes 2024: 12 cards, Wizard sheet with equipment kits A/B linked to the equipment, spell list link, 20-level table, 10 class features and 4 subclasses (Evoker with 5 features)');

  // Equipment: 450 Base items, weapon and armor tables, Longsword 2024 detail in Italian (metric weight, mastery), weapon rules
  await page.goto(`${base}/equipment`);
  await page.locator('[data-test=equipment-group]').first().waitFor({ timeout: 60000 });
  // Sections start closed (an index of the chapter): no rows until one is opened; "Espandi tutto" opens them all
  const closedRows = await page.locator('[data-test=equipment-row], [data-test=equipment-tile]').count();
  const groups = await page.locator('[data-test=equipment-group]').count();
  await page.locator('[data-test=equipment-group]', { hasText: 'Armi' }).first().click();
  await page.locator('[data-test=equipment-row]').first().waitFor({ timeout: 5000 });
  await page.locator('[data-test=equipment-group]', { hasText: 'Armi' }).first().click();
  await page.locator('[data-test=equipment-row]').first().waitFor({ state: 'detached', timeout: 5000 });
  await page.locator('[data-test=equipment-expand-all]').click();
  const openTiles = await page.locator('[data-test=equipment-tile]').count();
  await page.locator('[data-test=equipment-collapse-all]').click();
  results.push(`INFO equipment sections: ${groups} closed (rows=${closedRows}), expand all shows ${openTiles} tiles`);
  if (closedRows !== 0 || groups !== 11 || openTiles < 100) throw new Error('equipment sections do not open and close');
  ok('equipment: 11 sections closed by default, each opens and closes, expand/collapse all');
  const equipmentCount = async (expected) => {
    for (let i = 0; i < 100 && (await page.locator('[data-test=equipment-count]').innerText()).trim() !== expected; i++) await page.waitForTimeout(100);
    return (await page.locator('[data-test=equipment-count]').innerText()).trim();
  };
  const allEquipment = await equipmentCount('450 oggetti');
  await pickOption('equipment-ruleset', '5.5e (2024)');
  const equipment2024 = await equipmentCount('208 oggetti');
  await pickOption('equipment-category', 'Armi');
  const weapons2024 = await equipmentCount('38 oggetti');
  await pickOption('equipment-mastery', 'Prosciugamento');
  const sapWeapons = await equipmentCount('6 oggetti');
  await page.locator('[data-test=equipment-row]', { hasText: 'Spada lunga' }).first().click();
  await page.locator('[data-test=equipment-detail]').waitFor({ timeout: 15000 });
  await shot(page, 'equipment-detail', null);
  const longsword = await page.evaluate(() => ({
    name: document.querySelector('[data-test=equipment-name]').textContent.trim(),
    subtitle: document.querySelector('[data-test=equipment-subtitle]').textContent.trim(),
    stats: [...document.querySelectorAll('[data-test=equipment-stats] dd')].map((d) => d.textContent.replace(/\s+/g, ' ').trim()),
  }));
  await page.locator('[data-test=equipment-detail] button', { hasText: 'CHIUDI' }).click();
  await pickOption('equipment-category', 'Armature e scudi');
  await page.locator('[data-test=equipment-row]', { hasText: 'Cotta di maglia' }).first().click();
  await page.locator('[data-test=equipment-detail]').waitFor({ timeout: 15000 });
  const chainMail = [...(await page.locator('[data-test=equipment-stats] dd').allInnerTexts())].map((t) => t.trim());
  await page.locator('[data-test=equipment-detail] button', { hasText: 'CHIUDI' }).click();
  await page.locator('[data-test=equipment-rules-open]').click();
  const masteryRules = await page.locator('[data-test=equipment-mastery-rules] dt').count();
  await page.locator('[data-test=equipment-rules] button', { hasText: 'CHIUDI' }).click();
  results.push(`INFO equipment: ${allEquipment} | 2024=${equipment2024} weapons=${weapons2024} sap=${sapWeapons} | ${JSON.stringify(longsword)} | chain mail=${JSON.stringify(chainMail)} | mastery rules=${masteryRules}`);
  if (allEquipment !== '450 oggetti' || equipment2024 !== '208 oggetti' || weapons2024 !== '38 oggetti' || sapWeapons !== '6 oggetti' || longsword.name !== 'Spada lunga'
    || longsword.subtitle !== 'Arma da guerra da mischia' || longsword.stats.slice(0, 4).join(' | ') !== '15 mo | 1,5 kg | 1d8 taglienti | Versatile (1d10)' || !longsword.stats[4]?.startsWith('Prosciugamento. ')
    || chainMail.slice(0, 5).join(' | ') !== '75 mo | 27,5 kg | 16 | For 13 | Svantaggio' || masteryRules !== 8) throw new Error('unexpected equipment page');
  ok('equipment: 450 Base items (208 of 2024), category and mastery filters, Longsword 2024 (15 mo, 1,5 kg, 1d8 taglienti, Versatile, Prosciugamento), Chain Mail (CA 16, For 13) and the weapon rules');

  // Magic items: 276 items of 2014 in 9 closed categories, category filter, a search that finds a variant, the item
  // detail with its variants and a variant with the healing the sheet applies
  await page.goto(`${base}/magic-items`);
  await page.locator('[data-test=magic-group]').first().waitFor({ timeout: 60000 });
  const magicClosed = await page.locator('[data-test=magic-card]').count();
  const magicGroups = await page.locator('[data-test=magic-group]').count();
  const magicCount = async (expected) => {
    for (let i = 0; i < 100 && (await page.locator('[data-test=magic-count]').innerText()).trim() !== expected; i++) await page.waitForTimeout(100);
    return (await page.locator('[data-test=magic-count]').innerText()).trim();
  };
  const allMagic = await magicCount('276 oggetti');
  await pickOption('magic-type', 'Pozioni');
  const potions = await magicCount('25 oggetti');
  await page.locator('[data-test=magic-search]').fill('superiore');
  await page.locator('[data-test=magic-card]', { hasText: 'Pozione di guarigione' }).first().click();
  await page.locator('[data-test=magic-detail]').waitFor({ timeout: 15000 });
  const healingVariants = await page.locator('[data-test=magic-variants] tr').count();
  await page.locator('[data-test=magic-variant-link]', { hasText: 'Pozione di guarigione superiore' }).click();
  await page.locator('[data-test=magic-detail-name]', { hasText: 'Pozione di guarigione superiore' }).waitFor({ timeout: 15000 });
  const superior = {
    parent: (await page.locator('[data-test=magic-parent]').innerText()).trim(),
    onSheet: (await page.locator('[data-test=magic-on-sheet]').innerText()).trim(),
    table: await page.locator('[data-test=magic-description] table').count(),
  };
  await page.locator('[data-test=magic-detail] button', { hasText: 'CHIUDI' }).click();
  results.push(`INFO magic items: closed=${magicClosed} groups=${magicGroups} | ${allMagic} | potions=${potions} | healing variants=${healingVariants} | superior=${JSON.stringify(superior)}`);
  if (magicClosed !== 0 || magicGroups !== 9 || allMagic !== '276 oggetti' || potions !== '25 oggetti' || healingVariants !== 4
    || !/Pozione di guarigione/.test(superior.parent) || !/8d4\+8/.test(superior.onSheet) || superior.table !== 1) throw new Error('unexpected magic items page');
  ok('magic items: 276 items of 2014 in 9 closed categories, 25 potions, a search finds a variant, Potion of Healing with 4 variants, Superior (8d4+8 on the sheet)');

  // Rules glossary: 243 Base entries (155 of 2024, 88 of 2014), family filter, Prone 2024 with its own terms linked and "See also"
  await page.goto(`${base}/rules`);
  await page.locator('[data-test=rules-group]').first().waitFor({ timeout: 60000 });
  const closedRules = await page.locator('[data-test=rules-tile]').count();
  await page.locator('[data-test=rules-expand-all]').click();
  const openRules = await page.locator('[data-test=rules-tile]').count();
  await page.locator('[data-test=rules-collapse-all]').click();
  if (closedRules !== 0 || openRules !== 243) throw new Error(`glossary families do not open and close: closed=${closedRules} open=${openRules}`);
  const rulesCount = async (expected) => {
    for (let i = 0; i < 100 && (await page.locator('[data-test=rules-count]').innerText()).trim() !== expected; i++) await page.waitForTimeout(100);
    return (await page.locator('[data-test=rules-count]').innerText()).trim();
  };
  const allRules = await rulesCount('243 termini');
  await pickOption('rules-ruleset', '5.5e (2024)');
  const rules2024 = await rulesCount('155 termini');
  await pickOption('rules-category', 'Condizioni');
  const conditions2024 = await rulesCount('15 termini');
  await page.locator('[data-test=rules-tile]').filter({ has: page.locator('.rf-glossary-tile-name', { hasText: /^Prono$/ }) }).first().click();
  await page.locator('[data-test=rules-detail]').waitFor({ timeout: 15000 });
  const prone = await page.evaluate(() => ({
    name: document.querySelector('[data-test=rules-name]').textContent.trim(),
    tag: document.querySelector('[data-test=rules-tag]').textContent.trim(),
    terms: [...document.querySelectorAll('[data-test=rules-description] a.rf-term')].map((a) => a.textContent.trim()),
    url: location.pathname + location.search.replace(/=.*/, '='),
  }));
  await page.locator('[data-test=rules-detail] button', { hasText: 'CHIUDI' }).click();
  await page.locator('[data-test=rules-detail]').waitFor({ state: 'detached', timeout: 5000 });
  results.push(`INFO glossary: ${allRules} | 2024=${rules2024} conditions=${conditions2024} | prone ${JSON.stringify(prone)}`);
  if (allRules !== '243 termini' || rules2024 !== '155 termini' || conditions2024 !== '15 termini' || prone.name !== 'Prono' || prone.tag !== 'Condizione'
    || prone.terms.join(',') !== 'svantaggio,vantaggio' || prone.url !== '/rules?id=') throw new Error('unexpected glossary page');
  ok('glossary: 243 Base entries (155 of 2024), edition and family filters, Prone 2024 (Condizione) with its rules terms linked, opened at rules?id=');
  // Search: the entry named like the text comes first, before the ones that only mention it
  await page.goto(`${base}/rules`);
  await page.locator('[data-test=rules-group]').first().waitFor({ timeout: 60000 });
  await page.locator('[data-test=rules-search]').fill('Paralizzato');
  await page.locator('[data-test=rules-tile]').first().waitFor({ timeout: 15000 });
  for (let i = 0; i < 50 && await page.locator('[data-test=rules-tile] .rf-glossary-tile-name').count() < 2; i++) await page.waitForTimeout(100);
  const paralyzedOrder = (await page.locator('[data-test=rules-tile] .rf-glossary-tile-name').allInnerTexts()).map((t) => t.trim());
  results.push(`INFO glossary search "Paralizzato": ${paralyzedOrder.slice(0, 5).join(', ')}`);
  if (paralyzedOrder[0] !== 'Paralizzato' || paralyzedOrder.length < 2) throw new Error(`the condition is not the first result: ${paralyzedOrder.join(', ')}`);
  ok('list search: "Paralizzato" shows the condition first, then the entries that mention it');

  // Rules terms in the other modules: Command 2024 links "prono" and "azione bonus", with a tooltip and a link to the glossary
  await page.goto(`${base}/spells`);
  await page.locator('[data-test=spell-level-group]').first().waitFor({ timeout: 60000 });
  // Pins: the spells page pinned to the side menu from the top bar, then taken away
  await page.locator('[data-test=pin-page]').click();
  await page.locator('[data-test=nav-pin]').first().waitFor({ timeout: 5000 });
  const pinLabel = (await page.locator('[data-test=nav-pin] .sb-label').first().innerText()).trim();
  const pinPressed = await page.locator('[data-test=pin-page]').getAttribute('aria-pressed');
  await page.locator('[data-test=pin-page]').click();
  await page.locator('[data-test=nav-pins]').waitFor({ state: 'detached', timeout: 5000 });
  results.push(`INFO pins: label="${pinLabel}" pressed=${pinPressed}`);
  if (pinLabel !== 'Incantesimi' || pinPressed !== 'true') throw new Error(`unexpected pin: ${pinLabel} ${pinPressed}`);
  ok('pins: the spells page pinned to the side menu and taken away');
  await pickOption('spell-ruleset', '5.5e (2024)');
  await page.locator('[data-test=spell-search]').fill('comando');
  await page.locator('[data-test=spell-card]').filter({ has: page.locator('.rf-card-title', { hasText: /^Comando$/ }) }).first().click();
  await page.locator('[data-test=spell-detail]').waitFor({ timeout: 15000 });
  await page.locator('[data-test=spell-detail] a.rf-term').first().waitFor({ timeout: 30000 });
  const commandTerms = (await page.locator('[data-test=spell-detail] a.rf-term').allInnerTexts()).map((t) => t.trim());
  await page.locator('[data-test=spell-detail] a.rf-term', { hasText: 'prono' }).hover();
  await page.locator('.rf-term-tip.visible').waitFor({ timeout: 5000 });
  const tooltip = (await page.locator('.rf-term-tip').innerText()).replace(/\s+/g, ' ').trim();
  await page.locator('[data-test=spell-detail] a.rf-term', { hasText: 'prono' }).click();
  await page.locator('[data-test=rules-detail]').waitFor({ timeout: 15000 });
  const linkedEntry = (await page.locator('[data-test=rules-name]').textContent()).trim();
  results.push(`INFO glossary terms in Command 2024: ${JSON.stringify(commandTerms)} | tooltip="${tooltip.slice(0, 90)}" | link opens ${linkedEntry}`);
  if (commandTerms.join(',') !== 'prono,azione bonus' || !tooltip.startsWith('Prono Condizione Mentre ha la condizione di prono') || linkedEntry !== 'Prono') throw new Error('unexpected glossary links in spell texts');
  ok('glossary links: Command 2024 links "prono" and "azione bonus"; hover shows the Prone tooltip, click opens the glossary entry');

  // Random tables: the Base ones listed; one opened and rolled, its result highlighted among the rows, dice in the text rolled
  await page.goto(`${base}/tables`);
  await page.locator('[data-test=table-card]', { hasText: 'Tasche e borse' }).click();
  await page.locator('[data-test=table-detail]').waitFor({ timeout: 15000 });
  await page.locator('[data-test=table-roll-go]').click();
  await page.locator('[data-test=table-roll-text]').waitFor({ timeout: 15000 });
  const tableResult = (await page.locator('[data-test=table-roll-text]').innerText()).trim();
  const hits = await page.locator('[data-test=table-rows] tr.hit').count();
  if (hits !== 1 || tableResult.length < 3 || tableResult.includes('[[')) throw new Error(`random table roll: hits=${hits} result="${tableResult}"`);
  ok(`random tables: a Base table rolled, its result highlighted ("${tableResult.slice(0, 40)}")`);
  }

  // ===== Part "account": the menu, sign-up and e-mail confirmation, Homebrew, the account, passkeys, administration =====
  if (part('account')) {


  await page.goto(`${base}/account`);
  await page.getByText('Non hai un account? Registrati').waitFor({ timeout: 30000 });
  const collapsedLinks = await page.locator('[data-test=nav-compendium] a').count();
  if (collapsedLinks !== 0) throw new Error(`compendium group should start collapsed outside the compendium (${collapsedLinks} links)`);
  await page.locator('[data-test=nav-compendium] button').click();
  await page.locator('[data-test=nav-compendium] a').first().waitFor({ timeout: 5000 });
  await page.locator('[data-test=nav-compendium] button').click();
  // The "Compendio" icon does not move when the group opens (the sidebar keeps room for its scrollbar)
  const compendiumIcon = () => page.locator('[data-test=nav-compendium] button svg').first().evaluate((el) => { const r = el.getBoundingClientRect(); return `${Math.round(r.left)},${Math.round(r.top)}`; });
  const iconClosed = await compendiumIcon();
  // Every menu icon sits inside its entry (not on the hover edge) and in the same column as the "Compendio" icon
  // (measured on the account page, where the group starts closed: open it, measure, close it again)
  await page.locator('[data-test=nav-compendium] button').click();
  await page.locator('[data-test=nav-compendium] a').first().waitFor({ timeout: 5000 });
  const iconOpen = await compendiumIcon();
  // (a pixel of rounding is no jump)
  if (iconClosed.split(',').some((v, i) => Math.abs(Number(v) - Number(iconOpen.split(',')[i])) > 1)) throw new Error(`the compendium icon moves when the group opens: ${iconClosed} -> ${iconOpen}`);
  await page.locator('[data-test=nav-compendium] a').first().waitFor({ timeout: 5000 });
  const iconGaps = await page.evaluate(() => [...document.querySelectorAll('.sidebar .nav-link, .sidebar .rf-nav-group-toggle')].map((el) => {
    const icon = el.querySelector('svg').getBoundingClientRect();
    return { label: el.textContent.trim(), inset: Math.round(icon.left - el.getBoundingClientRect().left), left: Math.round(icon.left) };
  }));
  results.push(`INFO menu icons: ${iconGaps.map((g) => `${g.label}@${g.left}(+${g.inset})`).join(', ')}`);
  if (iconGaps.length !== 20 || iconGaps.some((g) => g.inset < 8) || new Set(iconGaps.map((g) => g.left)).size !== 1) throw new Error('menu icons are not padded or not aligned');
  await page.locator('[data-test=nav-compendium] button').click();
  // The "Strumenti" group: closed outside its pages, the dice tray, the session scheduler (new tab) and Lorebinder inside
  const toolsClosed = await page.locator('[data-test=nav-tools] a').count();
  await page.locator('[data-test=nav-tools] button').click();
  await page.locator('[data-test=nav-tools] a').first().waitFor({ timeout: 5000 });
  const tools = await page.locator('[data-test=nav-tools] a').evaluateAll((els) => els.map((a) => `${a.dataset.test}:${a.getAttribute('href')}:${a.getAttribute('target') || ''}`));
  results.push(`INFO tools: ${JSON.stringify(tools)}`);
  if (toolsClosed !== 0 || tools.join('|') !== 'nav-dice:dice:|nav-scheduler:scheduler/index.html:_top|nav-lorebinder:lorebinder/index.html:_top') throw new Error(`unexpected tools group: ${toolsClosed} ${JSON.stringify(tools)}`);
  await page.locator('[data-test=nav-tools] button').click();
  ok('"Compendio" menu group: Specie, Background, Talenti, Incantesimi, Classi, Equipaggiamento, and Glossario next to it; collapsed elsewhere and toggles on click; icons padded and aligned');
  // The menu folded to its icons and back: the name and the labels go, the icons stay in one column
  await shot(page, 'sidebar', null);
  await page.locator('[data-test=sidebar-collapse]').click();
  await page.waitForTimeout(400);
  const folded = await page.evaluate(() => ({
    width: Math.round(document.querySelector('.sidebar').getBoundingClientRect().width),
    labels: [...document.querySelectorAll('.sidebar .sb-label')].filter((el) => el.offsetParent !== null).length
  }));
  await page.locator('[data-test=nav-search]').hover();
  await shot(page, 'sidebar-folded', null);
  await page.locator('[data-test=sidebar-collapse]').click();
  await page.waitForTimeout(400);
  folded.back = Math.round(await page.evaluate(() => document.querySelector('.sidebar').getBoundingClientRect().width));
  results.push(`INFO folded menu: ${JSON.stringify(folded)}`);
  if (folded.width !== 64 || folded.labels !== 0 || folded.back !== 256) throw new Error(`unexpected folded menu: ${JSON.stringify(folded)}`);
  ok('side menu: 256 px, folded to 64 px with the icons only and back');
  await page.getByText('Non hai un account? Registrati').click();
  await page.locator('input[type=email]').fill(email);
  // Own show / hide button: visible before the field is touched, not only while typing as the browser's eye
  const pwdToggle = page.locator('[data-test=auth-password-toggle]');
  if (!(await pwdToggle.isVisible())) throw new Error('the show password button is not visible on the sign-in form');
  await page.locator('input[type=password]').fill(throwawayCredential);
  await page.locator('[data-test=account-area]').click();
  const toggleAfterBlur = await pwdToggle.isVisible();
  await pwdToggle.click();
  const shown = await page.locator('[data-test=auth-password]').evaluate((el) => ({ type: el.type, value: el.value }));
  const pressed = await pwdToggle.getAttribute('aria-pressed');
  await pwdToggle.click();
  const hiddenType = await page.locator('[data-test=auth-password]').getAttribute('type');
  results.push(`INFO password toggle: visible after leaving the field=${toggleAfterBlur} shown=${shown.type} pressed=${pressed} hidden again=${hiddenType}`);
  if (!toggleAfterBlur || shown.type !== 'text' || shown.value !== throwawayCredential || pressed !== 'true' || hiddenType !== 'password') throw new Error('the show / hide password button does not work');
  ok('password field: own show / hide button, visible before and after typing, toggles plain text and back');
  await page.getByRole('button', { name: 'Registrati' }).click();
  await page.locator('[data-test=account-area]', { hasText: email }).waitFor({ timeout: 30000 });
  const headerText = await page.locator('main .top-row').innerText();
  if (headerText.includes(email) || /Esci|Accedi/.test(headerText)) throw new Error(`account controls still in the header: ${headerText.replace(/\s+/g, ' ')}`);
  ok('registration signs the user in; the account sits at the bottom of the sidebar, not in the header');

  // New account: e-mail not confirmed yet, so the compendium asks to verify it instead of offering the create button
  await page.goto(`${base}/feats`);
  await page.locator('[data-test=verify-to-forge]').waitFor({ timeout: 30000 });
  ok('unconfirmed account sees "Verifica l\'email per forgiare" instead of the create button');

  // Without SMTP the API writes the confirmation link to its log (the UI job starts it with output in api.log)
  const link = readFileSync('../../api.log', 'utf8').match(new RegExp(`for ${email.replace(/[.]/g, '\\.')}: (\\S+)`))?.[1];
  if (!link || !link.startsWith(`${base}/confirm-email?`)) throw new Error(`confirmation link not found or not pointing to the client: ${link}`);
  // Another browser profile (isolated context, same account) that cannot receive tab messages
  const otherProfile = await browser.newContext();
  const otherPage = await otherProfile.newPage();
  await otherPage.goto(`${base}/feats`);
  await otherPage.evaluate((t) => localStorage.setItem('realmforge.auth', t), await page.evaluate(() => localStorage.getItem('realmforge.auth')));
  await otherPage.reload();
  const otherProfileReady = await otherPage.locator('[data-test=verify-to-forge]').waitFor({ timeout: 30000 }).then(() => true).catch(() => false);

  // The link opens in a new tab (as from an e-mail): it confirms, updates the tab already open and closes itself
  const linkTab = await context.newPage();
  await linkTab.goto(link);
  await linkTab.locator('[data-test=confirm-email-ok]').waitFor({ timeout: 30000 });
  await page.getByText('+ NUOVO TALENTO').waitFor({ timeout: 15000 });
  await linkTab.waitForEvent('close', { timeout: 10000 }).catch(() => {});
  results.push(`INFO confirmation tab closed by itself=${linkTab.isClosed()}`);
  if (!linkTab.isClosed()) { await linkTab.close(); }
  ok('confirmation link (to the client page) confirms the e-mail and the tab already open updates without reloading');

  if (otherProfileReady) {
    await otherPage.evaluate(() => window.dispatchEvent(new Event('focus')));
    await otherPage.getByText('+ NUOVO TALENTO').waitFor({ timeout: 15000 });
    ok('a window in another browser profile refreshes the e-mail status when it gets the focus');
  } else {
    results.push('INFO other-profile check skipped (token key not found)');
  }
  await otherProfile.close();

  await page.goto(`${base}/feats`);
  await page.locator('[data-test=feat-group]').first().waitFor({ timeout: 30000 });
  await page.getByText('+ NUOVO TALENTO').waitFor({ timeout: 30000 });
  if (await page.getByText('Accedi per forgiare').count() !== 0) throw new Error('create button still hidden after login');
  ok('signed-in user with a confirmed e-mail sees the create button');

  // Layout guard for the "Forgia Talento" modal (desktop width)
  await page.setViewportSize({ width: 1280, height: 900 });
  await page.getByText('+ NUOVO TALENTO').click();
  await page.locator('[data-test=prereq-level]').waitFor({ timeout: 15000 });
  const layout = await page.evaluate(() => {
    const box = (el) => el.getBoundingClientRect();
    const level = box(document.querySelector('[data-test=prereq-level]'));
    const feature = box(document.querySelector('[data-test=prereq-feature] .rf-custom-select-trigger'));
    const truncated = [...document.querySelectorAll('.rf-label-single-line')]
      .filter((l) => l.offsetParent !== null && l.scrollWidth > l.clientWidth + 1)
      .map((l) => l.textContent.trim());
    return { topDelta: Math.abs(level.top - feature.top), heightDelta: Math.abs(level.height - feature.height), truncated };
  });
  results.push(`INFO modal layout: top delta=${layout.topDelta.toFixed(1)}px, height delta=${layout.heightDelta.toFixed(1)}px, truncated labels=[${layout.truncated.join(', ')}]`);
  if (layout.topDelta > 2) throw new Error('level and feature controls are not aligned');
  if (layout.heightDelta > 4) throw new Error('level and feature controls have different heights');
  if (layout.truncated.length > 0) throw new Error(`truncated labels: ${layout.truncated.join(', ')}`);
  ok('feat modal layout: controls aligned, no truncated labels');
  await page.getByRole('button', { name: 'ANNULLA' }).click();

  // Backgrounds: page, "Forge Background" layout and end-to-end creation
  await page.goto(`${base}/backgrounds`);
  await page.getByText('+ NUOVO BACKGROUND').click();
  await page.locator('[data-test=bg-name-It]').waitFor({ timeout: 15000 });
  const bgLayout = await page.evaluate(() => {
    const top = (sel) => document.querySelector(sel).getBoundingClientRect().top;
    const truncated = [...document.querySelectorAll('.rf-label-single-line')]
      .filter((l) => l.offsetParent !== null && l.scrollWidth > l.clientWidth + 1)
      .map((l) => l.textContent.trim());
    return {
      topDelta: Math.abs(top('[data-test=bg-ruleset] .rf-custom-select-trigger') - top('[data-test=bg-origin-feat] .rf-custom-select-trigger')),
      truncated,
    };
  });
  results.push(`INFO background modal: top delta=${bgLayout.topDelta.toFixed(1)}px, truncated labels=[${bgLayout.truncated.join(', ')}]`);
  if (bgLayout.topDelta > 2) throw new Error('ruleset and origin feat controls are not aligned');
  if (bgLayout.truncated.length > 0) throw new Error(`truncated labels: ${bgLayout.truncated.join(', ')}`);

  await page.locator('[data-test=bg-origin-feat] .rf-custom-select-trigger').click();
  await page.locator('.rf-custom-select-option', { hasText: 'Allerta' }).click();
  await page.getByRole('button', { name: 'Intuizione' }).click();
  await page.getByRole('button', { name: 'Religione' }).click();
  await page.locator('[data-test=bg-name-It]').fill('Accolito UI');
  await page.locator('[data-test=bg-name-En]').fill('UI Acolyte');
  const defaultVisibility = (await page.locator('[data-test=visibility-picker] .rf-pill-btn.active').innerText()).trim();
  if (!/^privato$/i.test(defaultVisibility)) throw new Error(`new Homebrew should default to Privato, got ${defaultVisibility}`);
  await page.getByRole('button', { name: 'SALVA BACKGROUND' }).click();
  await page.locator('.rf-card', { hasText: 'Accolito UI' }).waitFor({ timeout: 15000 });
  const card = await page.locator('.rf-card', { hasText: 'Accolito UI' }).innerText();
  if (!card.includes('Allerta') || !card.includes('Intuizione')) throw new Error(`background card misses feat/skills: ${card.replace(/\s+/g, ' ')}`);
  if (!/privato/i.test(card)) throw new Error(`background card misses the Privato badge: ${card.replace(/\s+/g, ' ')}`);
  ok('background modal aligned; homebrew background created from the UI with origin feat and skills, private by default');

  await page.locator('.rf-card').filter({ has: page.locator('.rf-card-title', { hasText: /^Accolito UI$/ }) }).click();
  await page.locator('[data-test=share-private]').waitFor({ timeout: 15000 });
  await page.getByRole('button', { name: 'CHIUDI' }).click();
  ok('private Homebrew detail explains how to share it');

  // Origin filter (client-side, as on the species page): "Solo Homebrew" leaves only the background created above
  await page.locator('.rf-custom-select-trigger', { hasText: 'Tutte le Origini' }).click();
  await page.locator('.rf-custom-select-option', { hasText: 'Solo Homebrew' }).click();
  const homebrewTitles = (await page.locator('.rf-card .rf-card-title').allTextContents()).map((t) => t.trim()); // textContent: titles are uppercased by CSS
  results.push(`INFO backgrounds with "Solo Homebrew": ${homebrewTitles.join(', ')}`);
  if (homebrewTitles.join(',') !== 'Accolito UI') throw new Error(`origin filter: unexpected cards ${homebrewTitles.join(', ')}`);
  await page.locator('.rf-custom-select-trigger', { hasText: 'Solo Homebrew' }).click();
  await page.locator('.rf-custom-select-option', { hasText: 'Tutte le Origini' }).click();
  ok('background origin filter: "Solo Homebrew" shows only the user\'s Homebrew');

  // Exact title match: substring filters are case-insensitive ("Intuizione" contains "ui")
  // Many base backgrounds exist in both editions with the same name: pick each one by its edition badge
  const backgroundCard = (name, edition) => page.locator('.rf-card')
    .filter({ has: page.locator('.rf-card-title', { hasText: new RegExp(`^${name}$`) }) })
    .filter({ has: page.locator(`.badge-edition-${edition}`) });
  const acolyteCard = (edition) => backgroundCard('Accolito', edition);
  await acolyteCard('2014').click();
  await page.locator('[data-test=bg-characteristics]').waitFor({ timeout: 15000 });
  const tables = await page.locator('[data-test=bg-characteristics] .rf-dice-table').evaluateAll((ts) =>
    ts.map((t) => `${t.querySelector('th').textContent.trim()}x${t.querySelectorAll('tbody tr').length}`));
  results.push(`INFO Acolyte tables: ${tables.join(', ')}`);
  if (tables.join(',') !== 'd8x8,d6x6,d6x6,d6x6') throw new Error(`unexpected characteristic tables: ${tables.join(', ')}`);
  // One table per row: every table starts at the same x, on its own line, with the same width
  const boxes = await page.locator('[data-test=bg-characteristics] .rf-dice-table').evaluateAll((ts) => ts.map((t) => t.getBoundingClientRect()).map((r) => [Math.round(r.left), Math.round(r.top), Math.round(r.width)]));
  const stacked = boxes.every((b, i) => i === 0 || (b[0] === boxes[0][0] && b[2] === boxes[0][2] && b[1] > boxes[i - 1][1]));
  if (!stacked) throw new Error(`characteristic tables are not stacked: ${JSON.stringify(boxes)}`);
  const equipment = await page.locator('[data-test=bg-equipment] li').count();
  results.push(`INFO Acolyte equipment items=${equipment}`);
  if (equipment !== 6) throw new Error(`expected 6 equipment items, got ${equipment}`);
  // Equipment ledger: plain lines without markers, the coin pouch with its value in gold on the right
  const ledger = await page.evaluate(() => {
    const items = [...document.querySelectorAll('[data-test=bg-equipment] li')];
    return {
      bullets: getComputedStyle(items[0]).listStyleType,
      marker: getComputedStyle(items[0], '::before').content,
      coins: items.filter((li) => li.classList.contains('rf-loadout-coins')).map((li) => li.textContent.replace(/\s+/g, ' ').trim()),
      title: getComputedStyle(document.querySelector('[data-test=bg-equipment] .rf-loadout-title')).color,
    };
  });
  results.push(`INFO equipment ledger: ${JSON.stringify(ledger)}`);
  if (ledger.bullets !== 'none' || (ledger.marker !== 'none' && ledger.marker !== 'normal') || ledger.coins.length !== 1 || !ledger.coins[0].endsWith('15 mo')) throw new Error('unexpected equipment ledger');
  const source = (await page.locator('[data-test=content-source]').first().innerText()).trim();
  const badge = (await page.locator('.rf-modal-dialog [data-test=content-badge]').first().textContent()).trim(); // textContent: the badge CSS uppercases the rendered text
  results.push(`INFO Acolyte badge='${badge}' source='${source}'`);
  if (badge !== 'Base' || source !== 'Fonte: SRD 5.1') throw new Error(`unexpected badge/source: ${badge} / ${source}`);
  await page.getByRole('button', { name: 'CHIUDI' }).click();
  ok('SRD Acolyte: four stacked characteristic tables (d8, d6, d6, d6), equipment as a ledger with the coin pouch value in gold, badge "Base", source SRD 5.1');

  await acolyteCard('2024').click();
  await page.locator('[data-test=bg-equipment-b]').waitFor({ timeout: 15000 });
  const meta2024 = (await page.locator('.rf-modal-dialog .rf-meta-row').innerText()).replace(/\s+/g, ' ');
  const items2024 = await page.locator('[data-test=bg-equipment-a] li').count();
  const gold2024 = (await page.locator('[data-test=bg-equipment-b]').innerText()).replace(/\s+/g, ' ');
  const source2024 = (await page.locator('[data-test=content-source]').first().innerText()).trim();
  results.push(`INFO Acolyte 2024: items=${items2024} gold='${gold2024}' source='${source2024}'`);
  if (!meta2024.includes('Iniziato alla Magia') || !meta2024.includes('(Chierico)')) throw new Error(`Acolyte 2024 misses its origin feat: ${meta2024}`);
  if (items2024 !== 6 || !gold2024.includes('50') || source2024 !== 'Fonte: SRD 5.2') throw new Error(`unexpected Acolyte 2024 equipment/source: ${items2024} / ${gold2024} / ${source2024}`);
  await page.getByRole('button', { name: 'CHIUDI' }).click();
  ok('SRD 5.2 Acolyte: Magic Initiate (Cleric), equipment options A (6 items) and B (50 gp), source SRD 5.2');

  await backgroundCard('Ciarlatano', '2014').click();
  await page.locator('[data-test=bg-characteristics]').waitFor({ timeout: 15000 });
  const schemes = await page.locator('.rf-modal-dialog table:not(.rf-dice-table) tbody tr').count();
  const charlatanSource = (await page.locator('[data-test=content-source]').first().innerText()).trim();
  results.push(`INFO Charlatan schemes rows=${schemes} source='${charlatanSource}'`);
  if (schemes !== 6 || charlatanSource !== 'Fonte: testo RealmForge') throw new Error(`unexpected Charlatan detail: rows=${schemes} source=${charlatanSource}`);
  await page.getByRole('button', { name: 'CHIUDI' }).click();
  ok('Charlatan: schemes table rendered from Markdown (6 rows), source RealmForge');

  // Species: text search on name and description, with a dedicated message when nothing matches. Now and then the page
  // took more than 30 s to load here: what it waited for is written down, and the page is loaded once more
  await page.goto(`${base}/species`);
  try {
    await page.locator('.rf-card').first().waitFor({ timeout: 30000 });
  } catch {
    results.push(`WARN species slow to load, requests: ${lastRequests(25)}`);
    await page.reload();
    await page.locator('.rf-card').first().waitFor({ timeout: 30000 });
  }
  const speciesTotal = await page.locator('.rf-card').count();
  await page.waitForTimeout(1000);
  const infoCallsBefore = authCalls.filter((c) => c.includes('/manage/info')).length;
  await page.locator('[data-test=species-search]').fill('nano');
  await page.locator('.rf-card .rf-card-title', { hasText: /^Nano$/ }).first().waitFor({ timeout: 10000 });
  const speciesFound = await page.locator('.rf-card').count();
  await page.locator('[data-test=species-search]').fill('zzzz');
  await page.locator('[data-test=species-empty]', { hasText: 'Nessuna specie corrisponde alla ricerca.' }).waitFor({ timeout: 10000 });
  const infoCallsWhileTyping = authCalls.filter((c) => c.includes('/manage/info')).length - infoCallsBefore;
  results.push(`INFO species search: total=${speciesTotal} "nano"=${speciesFound} account calls while typing=${infoCallsWhileTyping}`);
  if (speciesFound < 1 || speciesFound >= speciesTotal) throw new Error(`species search did not filter: ${speciesFound}/${speciesTotal}`);
  // The create button reads the cached sign-in state: typing in the search must not call the account API
  if (infoCallsWhileTyping !== 0) throw new Error(`${infoCallsWhileTyping} account API calls while typing in the search`);
  ok('species search filters by text and explains when nothing matches');

  // Search page before typing: the sections with their size, the conditions to look up, the entries opened lately
  await page.goto(`${base}/search`);
  await page.locator('[data-test=search-category] .rf-search-category-count').first().waitFor({ timeout: 30000 });
  await page.locator('[data-test=search-quick-pill]').first().waitFor({ timeout: 30000 });
  const hub = await page.evaluate(() => ({
    categories: document.querySelectorAll('[data-test=search-category]').length,
    spells: document.querySelector('[data-test=search-category][data-kind=spell] .rf-search-category-count')?.textContent.trim(),
    pills: document.querySelectorAll('[data-test=search-quick-pill]').length,
    groups: [...document.querySelectorAll('.rf-search-quick-label')].map((p) => p.textContent.trim()).join(','),
    monsters: document.querySelector('[data-test=search-category][data-kind=monster] .rf-search-category-count')?.textContent.trim(),
    npcs: document.querySelector('[data-test=search-category][data-kind=npc] .rf-search-category-count')?.textContent.trim()
  }));
  await page.locator('[data-test=search-edition-1]').click();
  hub.spells2014 = (await page.locator('[data-test=search-category][data-kind=spell] .rf-search-category-count').innerText()).trim();
  await page.locator('[data-test=search-edition-2]').click();
  await shot(page, 'search-hub', 'main');
  // A condition from the quick reference opens its glossary entry and is remembered
  await page.locator('[data-test=search-quick-pill]', { hasText: /^Prono$/ }).click();
  await page.waitForURL(/\/rules\?id=/, { timeout: 15000 });
  await page.goto(`${base}/search`);
  await page.locator('[data-test=search-recent-item]').first().waitFor({ timeout: 15000 });
  hub.recent = (await page.locator('[data-test=search-recent-item]').first().innerText()).replace(/\s+/g, ' ').trim();
  // The random entry of the chosen chip
  await page.locator('[data-test=search-chip-monster]').click();
  await page.locator('[data-test=search-random]').click();
  await page.waitForURL(/\/monsters\?id=/, { timeout: 15000 });
  results.push(`INFO search hub: ${JSON.stringify(hub)}`);
  if (hub.categories !== 8 || hub.spells !== '391' || hub.spells2014 !== '361' || hub.pills < 30 || hub.groups !== 'Condizioni,Azioni,Regole da tavolo'
    || !/441 in/.test(hub.monsters ?? '') || !['', '0'].includes(hub.npcs ?? '') || !/Prono/.test(hub.recent)) throw new Error(`unexpected search hub: ${JSON.stringify(hub)}`);
  ok('search page: 8 sections (every statblock among monsters, NPCs on their own, the other edition named when one has none), quick reference by family (conditions, actions, table rules), opened entries remembered, random monster from the chip');

  // Global search: Italian and English names, results grouped by section with the edition
  await page.goto(`${base}/search?q=palla di fuoco`);
  await page.locator('[data-test=search-hit]').first().waitFor({ timeout: 30000 });
  const searchFireball = (await page.locator('[data-test=search-group][data-kind=spell] [data-test=search-hit]').first().innerText()).replace(/\s+/g, ' ').trim();
  await page.locator('[data-test=search-input]').fill('goblin');
  await page.locator('[data-test=search-group][data-kind=monster]').waitFor({ timeout: 15000 });
  const searchGroups = await page.locator('[data-test=search-group]').evaluateAll((els) => els.map((e) => e.getAttribute('data-kind')).join(','));
  await shot(page, 'search', 'main');
  // The "Regole" chip keeps only the glossary
  await page.locator('[data-test=search-chip-rule]').click();
  await page.locator('[data-test=search-none]').waitFor({ timeout: 15000 });
  await page.locator('[data-test=search-chip-all]').click();
  await page.locator('[data-test=search-group][data-kind=monster]').waitFor({ timeout: 15000 });
  await page.locator('[data-test=search-input]').fill('zzqqxx');
  await page.locator('[data-test=search-none]').waitFor({ timeout: 15000 });
  results.push(`INFO search: fireball='${searchFireball}' goblin groups=${searchGroups}`);
  if (!/Palla di Fuoco/i.test(searchFireball) || !/Fireball/.test(searchFireball) || !searchGroups.startsWith('monster')) throw new Error('unexpected global search results');
  ok('global search: "palla di fuoco" finds the spell with its English name, "goblin" the monsters first, nothing for nonsense');

  // Account page: profile, Homebrew counts (the UI created one background) and password change
  await page.goto(`${base}/account`);
  await page.locator('[data-test=account-role]').waitFor({ timeout: 30000 });
  const role = (await page.locator('[data-test=account-role]').innerText()).trim();
  const emailStatus = (await page.locator('[data-test=account-email-status]').innerText()).trim();
  if (emailStatus !== 'verificata' || await page.locator('[data-test=account-verify]').count() !== 0) throw new Error(`unexpected e-mail status: ${emailStatus}`);
  // The account page is split in tabs: the Homebrew counts, the Base content and the trash are under "I tuoi Homebrew"
  await page.locator('[data-test=account-tab-content]').click();
  await page.locator('[data-test=account-homebrew]').waitFor({ timeout: 15000 });
  const stats = (await page.locator('[data-test=account-homebrew] .rf-account-stat').allInnerTexts()).map((t) => t.replace(/\s+/g, ' ').trim());
  results.push(`INFO account role='${role}' homebrew=[${stats.join(' | ')}]`);
  if (!/^utente$/i.test(role) || !stats.some((t) => /^0 talenti$/i.test(t)) || !stats.some((t) => /^1 background$/i.test(t))) throw new Error('unexpected account summary');
  // Base content per section and edition, moved here from the dashboard (Homebrew is not counted)
  await page.locator('[data-test=account-compendium-equipment]').waitFor({ timeout: 30000 });
  const compendium = await page.evaluate(() => Object.fromEntries([...document.querySelectorAll('[data-test=account-compendium] tbody tr')]
    .map((tr) => [tr.getAttribute('data-test').replace('account-compendium-', ''), [...tr.querySelectorAll('td.rf-num')].map((td) => td.textContent.trim()).join('/')])));
  results.push(`INFO account compendium (2024/2014): ${JSON.stringify(compendium)}`);
  if (JSON.stringify(compendium) !== JSON.stringify({ rules: '155/88', species: '10/9', backgrounds: '16/13', feats: '75/42', spells: '391/361', classes: '12/12', equipment: '208/242', monsters: '0/441' })) throw new Error('unexpected compendium counts in the account');
  ok('account: Base content per section and edition (glossary 155+88, species 10+9, backgrounds 16+13, feats 75+42, spells 391+361, classes 12+12, equipment 208+242)');
  const newCredential = ['Rf', crypto.randomUUID(), 'B!'].join('-');
  // Password, e-mail, passkeys and account deletion: under the account details, in the "Profilo" tab
  await page.locator('[data-test=account-tab-profile]').click();
  await page.locator('[data-test=pwd-current]').fill('wrong-password-1A!');
  await page.locator('[data-test=pwd-new]').fill(newCredential);
  // Live check of the repetition: silent while it is still a beginning of the new password, a warning on a typo, a confirmation when equal
  const matchHint = async () => (await page.locator('[data-test=pwd-match]').innerText()).trim();
  await page.locator('[data-test=pwd-repeat]').fill(newCredential.slice(0, 6));
  const whileTyping = await matchHint();
  await page.locator('[data-test=pwd-repeat]').fill(`${newCredential.slice(0, 6)}#`);
  await page.locator('[data-test=pwd-match]', { hasText: 'diversa' }).waitFor({ timeout: 5000 });
  const typo = await matchHint();
  const typoInvalid = await page.locator('[data-test=pwd-repeat]').getAttribute('aria-invalid');
  await page.locator('[data-test=pwd-repeat]').fill(newCredential);
  await page.locator('[data-test=pwd-match]', { hasText: 'coincidono' }).waitFor({ timeout: 5000 });
  const typoCleared = await page.locator('[data-test=pwd-repeat]').getAttribute('aria-invalid');
  results.push(`INFO repeat check: typing='${whileTyping}' typo='${typo}' (aria-invalid=${typoInvalid}) equal='${await matchHint()}'`);
  if (whileTyping !== '' || typoInvalid !== 'true' || typoCleared !== null) throw new Error('the repeated password check does not react as expected');
  ok('change password: the repeated password is checked while typing (silent, warning on a typo, confirmation when equal)');
  await page.getByRole('button', { name: 'Aggiorna password' }).click();
  await page.getByText('La password attuale non è corretta.').waitFor({ timeout: 15000 });
  await page.locator('[data-test=pwd-current]').fill(throwawayCredential);
  await page.getByRole('button', { name: 'Aggiorna password' }).click();
  await page.getByText('Password aggiornata.').waitFor({ timeout: 15000 });
  ok('account page: role "Utente", Homebrew counts (0 feats, 1 background), password change rejects a wrong current password and succeeds with the right one');
  // Account deletion asks for the password: a wrong one is refused and the account stays (the dialog is then closed)
  await page.locator('[data-test=account-delete-open]').click();
  await page.locator('[data-test=account-delete-confirm]').waitFor({ timeout: 5000 });
  await page.locator('[data-test=account-delete-password]').fill('wrong-password-1A!');
  await page.locator('[data-test=account-delete-yes]').click();
  await page.locator('[data-test=account-delete-error]', { hasText: 'Password non corretta' }).waitFor({ timeout: 15000 });
  await shot(page, 'account-delete', '[data-test=account-delete-confirm]');
  await page.locator('[data-test=account-delete-confirm]').getByRole('button', { name: 'Annulla' }).click();
  await page.locator('[data-test=account-delete-confirm]').waitFor({ state: 'detached', timeout: 5000 });
  await shot(page, 'account-danger', '[data-test=account-delete]');
  ok('account deletion: the dialog asks for the password, a wrong one is refused and nothing is deleted');

  // Passkey with Chromium's virtual authenticator (fingerprint simulated): added on the account page, then used to sign in
  const cdp = await context.newCDPSession(page);
  await cdp.send('WebAuthn.enable');
  const { authenticatorId } = await cdp.send('WebAuthn.addVirtualAuthenticator', { options: {
    protocol: 'ctap2', transport: 'internal', hasResidentKey: true, hasUserVerification: true, isUserVerified: true, automaticPresenceSimulation: true } });
  await page.locator('[data-test=account-passkey-name]').fill('Portatile CI');
  await page.locator('[data-test=account-passkey-add]').click();
  await page.locator('[data-test=account-passkey]', { hasText: 'Portatile CI' }).waitFor({ timeout: 15000 });
  const passkeyMessage = (await page.locator('[data-test=account-passkey-message]').innerText()).trim();
  await shot(page, 'account-passkeys', '[data-test=account-passkeys]');
  // The same device again: the browser refuses a second passkey for the account
  await page.locator('[data-test=account-passkey-add]').click();
  await page.locator('[data-test=account-passkey-message]', { hasText: 'già una passkey' }).waitFor({ timeout: 15000 });
  // Signed out with the (virtual) finger away: the e-mail field offers the passkey (autofill) without signing in by itself
  await cdp.send('WebAuthn.setAutomaticPresenceSimulation', { authenticatorId, enabled: false });
  await page.locator('[data-test=account-logout]').click();
  await page.locator('[data-test=auth-passkey]').waitFor({ timeout: 15000 });
  const autofillField = await page.locator('[data-test=auth-email]').getAttribute('autocomplete');
  await shot(page, 'login-passkey', 'main');
  // The errors handled on the account page (wrong password of the deletion, a refused passkey) do not raise the page banner
  const bannerOnLogin = await page.locator('[data-test=api-error]').count();
  // The finger back: the button signs in (the pending autofill request may answer first, it signs in all the same)
  await cdp.send('WebAuthn.setAutomaticPresenceSimulation', { authenticatorId, enabled: true });
  await page.locator('[data-test=auth-passkey]').click({ timeout: 5000 }).catch(() => {});
  await page.locator('[data-test=account-area]', { hasText: email }).waitFor({ timeout: 30000 });
  if (autofillField !== 'username webauthn') throw new Error(`e-mail field without the passkey autofill: ${autofillField}`);
  const credentials = (await cdp.send('WebAuthn.getCredentials', { authenticatorId })).credentials.length;
  // The virtual authenticator answers the e-mail field's passkey request with no one choosing it (a real browser waits
  // for a pick): it goes, so the later visits to the sign-in page stay signed out
  await cdp.send('WebAuthn.removeVirtualAuthenticator', { authenticatorId });
  results.push(`INFO passkey: added='${passkeyMessage}' credentials on the device=${credentials}`);
  if (!/aggiunta/i.test(passkeyMessage) || credentials !== 1 || bannerOnLogin !== 0) throw new Error(`unexpected passkey flow (banner=${bannerOnLogin})`);
  ok('passkey: added from the account page with a (virtual) fingerprint, a second one on the same device refused, sign-out and sign-in with the passkey');

  // Administration (admin-ui@example.com is in Auth:AdminEmails in this job): figures, an account suspended,
  // reactivated and deleted, the Homebrew moderation; an ordinary account is turned away
  await page.goto(`${base}/admin`);
  await page.locator('[data-test=admin-denied]').waitFor({ timeout: 30000 });
  const apiBase = 'http://localhost:5080';
  const adminCredential = ['Rf', crypto.randomUUID(), 'A!'].join('-');
  const victim = `victim${Date.now()}@example.com`;
  for (const who of ['admin-ui@example.com', victim]) {
    // The origin of the client: the links of the e-mails lead there
    await context.request.post(`${apiBase}/api/auth/register`, { headers: { Origin: base }, data: { email: who, password: adminCredential } });
  }
  // An address of Auth:AdminEmails counts only once confirmed: the link is in the log of the API
  let adminLink;
  for (let i = 0; i < 40 && !adminLink; i++) {
    adminLink = readFileSync('../../api.log', 'utf8').match(/for admin-ui@example\.com: (\S+)/)?.[1];
    if (!adminLink) await page.waitForTimeout(500);
  }
  if (!adminLink) throw new Error('confirmation link of the administrator not found in the API log');
  const confirmContext = await browser.newContext();
  const confirmPage = await confirmContext.newPage();
  await confirmPage.goto(adminLink);
  await confirmPage.locator('[data-test=confirm-email-ok]').waitFor({ timeout: 30000 });
  await confirmContext.close();
  const adminLogin = await (await context.request.post(`${apiBase}/api/auth/login`, { data: { email: 'admin-ui@example.com', password: adminCredential } })).json();
  const adminContext = await browser.newContext({ viewport: { width: 1280, height: 900 } });
  await adminContext.addInitScript((tokens) => localStorage.setItem('realmforge.auth', tokens), JSON.stringify({
    AccessToken: adminLogin.accessToken, RefreshToken: adminLogin.refreshToken, ExpiresAt: new Date(Date.now() + adminLogin.expiresIn * 1000).toISOString() }));
  const admin = await adminContext.newPage();
  await admin.goto(`${base}/admin`);
  await admin.locator('[data-test=admin-stats]').waitFor({ timeout: 30000 });
  const adminStats = (await admin.locator('[data-test=admin-stats]').innerText()).replace(/\s+/g, ' ').trim();
  await admin.locator('[data-test=admin-user-search]').fill(victim);
  const victimRow = admin.locator('[data-test=admin-user]', { hasText: victim });
  await victimRow.waitFor({ timeout: 15000 });
  // The achievements of the account: a secret one given (its die with it), then revoked
  await victimRow.locator('[data-test=admin-user-achievements]').click();
  const frost = admin.locator('[data-test=admin-achievement][data-key=frost]');
  await frost.waitFor({ timeout: 15000 });
  const achievementRows = await admin.locator('[data-test=admin-achievement]').count();
  await frost.locator('[data-test=admin-achievement-grant]').click();
  await admin.locator('[data-test=admin-achievement][data-key=frost][data-earned=true]').waitFor({ timeout: 15000 });
  await shot(admin, 'admin-achievements', '[data-test=admin-achievements]');
  await frost.locator('[data-test=admin-achievement-revoke]').click();
  await admin.locator('[data-test=admin-achievement][data-key=frost][data-earned=false]').waitFor({ timeout: 15000 });
  // The frames for the tokens, given on their own and taken back
  const flame = admin.locator('[data-test=admin-frame][data-frame=arcane-flame]');
  await flame.locator('[data-test=admin-frame-grant]').click();
  await admin.locator('[data-test=admin-frame][data-frame=arcane-flame][data-unlocked=true]').waitFor({ timeout: 15000 });
  await flame.locator('[data-test=admin-frame-revoke]').click();
  await admin.locator('[data-test=admin-frame][data-frame=arcane-flame][data-unlocked=false]').waitFor({ timeout: 15000 });
  await admin.locator('[data-test=admin-achievements-close]').click();
  if (achievementRows !== 34) throw new Error(`unexpected achievements in the administration: ${achievementRows}`);
  ok('administration: the 34 achievements of an account, a secret one given and revoked, a token frame given without its trophy and taken back');
  await victimRow.locator('[data-test=admin-user-suspend]').click();
  await admin.locator('[data-test=admin-suspend-7]').click();
  await admin.locator('[data-test=admin-suspend-yes]').click();
  await victimRow.locator('[data-test=admin-user-locked]').waitFor({ timeout: 15000 });
  const lockedLogin = (await context.request.post(`${apiBase}/api/auth/login`, { data: { email: victim, password: adminCredential } })).status();
  await shot(admin, 'admin-users', 'main');
  await victimRow.locator('[data-test=admin-user-reactivate]').click();
  await victimRow.locator('[data-test=admin-user-suspend]').waitFor({ timeout: 15000 });
  const unlockedLogin = (await context.request.post(`${apiBase}/api/auth/login`, { data: { email: victim, password: adminCredential } })).status();
  await victimRow.locator('[data-test=admin-user-delete]').click();
  await admin.locator('[data-test=admin-delete-yes]').click();
  await victimRow.waitFor({ state: 'detached', timeout: 15000 });
  await admin.locator('[data-test=admin-tab-homebrew]').click();
  await admin.locator('[data-test=admin-homebrew-filter] .rf-pill-btn').last().click();
  await admin.locator('[data-test=admin-homebrew-entry]').first().waitFor({ timeout: 15000 });
  const moderated = await admin.locator('[data-test=admin-homebrew-entry]').count();
  await shot(admin, 'admin-homebrew', 'main');
  await adminContext.close();
  results.push(`INFO admin: stats='${adminStats}' locked login=${lockedLogin} reactivated login=${unlockedLogin} homebrew rows=${moderated}`);
  if (lockedLogin !== 401 || unlockedLogin !== 200 || moderated < 1 || !/account/i.test(adminStats)) throw new Error('unexpected administration page');
  ok('administration: ordinary account turned away; figures, a suspended account cannot sign in until reactivated, then deleted; Homebrew listed for moderation');

  // Monsters, NPCs and a magic item: they need an account, not the characters
  // Monsters: 441 statblocks of 2014 (the base NPCs too) grouped by type, type filter, the Goblin's statblock, a Homebrew variant made from it (then deleted)
  await page.goto(`${base}/monsters`);
  await page.locator('[data-test=monster-group]').first().waitFor({ timeout: 60000 });
  const monsterCount = async (expected) => {
    for (let i = 0; i < 100 && (await page.locator('[data-test=monster-count]').innerText()).trim() !== expected; i++) await page.waitForTimeout(100);
    return (await page.locator('[data-test=monster-count]').innerText()).trim();
  };
  const monsterUi = { all: await monsterCount('441 mostri') };
  await pickOption('monster-type', 'Drago');
  monsterUi.dragons = await monsterCount('46 mostri');
  await pickOption('monster-type', 'Tutti i tipi');
  await page.locator('[data-test=monster-search]').fill('goblin');
  monsterUi.goblins = await monsterCount('7 mostri');
  await shot(page, 'monsters-goblins', 'main');
  await page.locator('[data-test=monster-card]').filter({ has: page.locator('.rf-card-title', { hasText: /^Goblin$/ }) }).click();
  await page.locator('[data-test=monster-statblock]').waitFor({ timeout: 15000 });
  const goblinBlock = (await page.locator('[data-test=monster-statblock]').innerText()).replace(/\s+/g, ' ');
  monsterUi.statblock = ['Classe Armatura 15 (armatura di cuoio, scudo)', 'Punti Ferita 7 (2d6)', 'Sfida 1/4 50 PE', 'Fuga agile'].filter((t) => goblinBlock.includes(t)).length;
  await page.locator('[data-test=monster-variant]').click();
  await page.locator('[data-test=monster-form]').waitFor({ timeout: 15000 });
  await page.locator('[data-test=monster-form-hp]').fill('12');
  await page.locator('[data-test=monster-form-save]').click();
  await page.locator('[data-test=monster-detail-name]', { hasText: 'Goblin (variante)' }).waitFor({ timeout: 15000 });
  monsterUi.variantOf = (await page.locator('[data-test=monster-variant-of]').innerText()).trim();
  monsterUi.variantHp = (await page.locator('[data-test=monster-statblock]').innerText()).replace(/\s+/g, ' ').includes('Punti Ferita 12');
  await page.locator('[data-test=monster-delete]').click();
  await page.locator('[data-test=monster-delete-yes]').click();
  await page.locator('[data-test=monster-detail]').waitFor({ state: 'detached', timeout: 15000 });
  results.push(`INFO monsters: ${JSON.stringify(monsterUi)}`);
  if (monsterUi.all !== '441 mostri' || monsterUi.dragons !== '46 mostri' || monsterUi.goblins !== '7 mostri' || monsterUi.statblock !== 4
    || !/Goblin/.test(monsterUi.variantOf) || !monsterUi.variantHp) throw new Error(`unexpected monsters page: ${JSON.stringify(monsterUi)}`);
  ok('monsters: 441 statblocks of 2014 (the 21 base NPCs included), 46 dragons, 7 goblinoids, the Goblin statblock, a Homebrew variant with its own hit points (then deleted)');
  // NPC registry: only the NPCs written by users (the base statblocks stay among the monsters); an account without NPCs sees
  // the empty cast with three statblocks to start from; the veteran becomes Brannoc (role, place, attitude, secrets,
  // tactics), its dossier (vitals, hit points for the table, attacks with their rolls), its card and filters, then deleted;
  // "Crea PNG" from a monster opens the NPC editor with that statblock
  await page.goto(`${base}/npcs`);
  await page.locator('[data-test=npc-empty-state]').waitFor({ timeout: 60000 });
  const npcCount = async (expected) => {
    const read = async () => Number(((await page.locator('[data-test=npc-count]').innerText()).match(/\d+/) ?? ['-1'])[0]);
    for (let i = 0; i < 100 && (await read()) !== expected; i++) await page.waitForTimeout(100);
    return read();
  };
  const npcUi = {
    title: (await page.locator('[data-test=npc-page-title]').innerText()).trim(),
    count: await npcCount(0),
    cards: await page.locator('[data-test=npc-card]').count(),
    starters: await page.locator('[data-test=npc-starter]').count()
  };
  await shot(page, 'npcs-empty', 'main');
  // "Improvvisa PNG" fills the editor with a name, a trade, an attitude and a hook
  await page.locator('[data-test=npc-improvise]').click();
  await page.locator('[data-test=monster-form]').waitFor({ timeout: 15000 });
  npcUi.randomName = (await page.locator('[data-test=monster-form-name]').inputValue()).length > 0;
  npcUi.randomRole = (await page.locator('[data-test=npc-form-role]').inputValue()).length > 0;
  await page.locator('[data-test=monster-form]').getByRole('button', { name: 'Annulla' }).click();
  // The veteran of the starters, with a name and the dossier
  await page.locator('[data-test=npc-starter]').nth(1).locator('[data-test=npc-starter-clone]').click();
  await page.locator('[data-test=npc-form-head]').waitFor({ timeout: 15000 });
  await pickOption('npc-form-attitude', 'Amichevole');
  await page.locator('[data-test=monster-form-name]').fill('Brannoc');
  await page.locator('[data-test=npc-form-role]').fill('Locandiere');
  await page.locator('[data-test=npc-form-ancestry]').fill('Nano delle colline');
  await page.locator('[data-test=npc-form-location]').fill('Locanda del Cervo');
  await page.locator('[data-test=monster-form-personality]').fill('Parla poco e asciuga sempre lo stesso boccale.');
  await page.locator('[data-test=monster-form-secrets]').fill('Nasconde la chiave della cripta.');
  await page.locator('[data-test=monster-form-tactics]').fill('Difende il bancone con lo spadone.');
  await page.locator('[data-test=npc-form-faction]').fill('Rete del Cervo');
  await page.locator('[data-test=npc-form-dc] input').fill('15');
  await page.locator('[data-test=monster-form-goal]').fill('Saldare il debito con la gilda.');
  await page.locator('[data-test=monster-form-save]').click();
  await page.waitForURL(/\/npcs\/[0-9a-f-]{36}$/, { timeout: 15000 });
  await page.locator('[data-test=npc-sheet-name]').waitFor({ timeout: 15000 });
  npcUi.sheet = {
    name: (await page.locator('[data-test=npc-sheet-name]').innerText()).trim(),
    role: (await page.locator('[data-test=npc-sheet-role]').innerText()).trim(),
    archetype: (await page.locator('[data-test=npc-sheet-archetype]').innerText()).trim(),
    attitude: (await page.locator('[data-test=npc-sheet-attitude]').innerText()).trim(),
    location: (await page.locator('[data-test=npc-sheet-location]').innerText()).trim(),
    personality: /boccale/.test(await page.locator('[data-test=npc-personality]').innerText()),
    secrets: /cripta/.test(await page.locator('[data-test=npc-secrets]').innerText()),
    faction: (await page.locator('[data-test=npc-sheet-faction]').innerText()).trim(),
    social: (await page.locator('[data-test=npc-social]').innerText()).replace(/\s+/g, ' ').trim(),
    basedOn: (await page.locator('[data-test=npc-sheet-variant-of]').innerText()).replace(/\s+/g, ' ').trim()
  };
  await shot(page, 'npc-sheet', 'main');
  // The combat view: the veteran's weapons with their rolls, hit points counted for the table, the tactics
  await page.locator('[data-test=npc-tab-combat]').click();
  await page.locator('[data-test=npc-hp-tracker]').waitFor({ timeout: 10000 });
  await page.locator('[data-test=npc-hp-damage]').click();
  npcUi.sheet.weapons = await page.locator('[data-test=npc-weapon]').count();
  npcUi.sheet.hp = (await page.locator('[data-test=npc-hp]').innerText()).trim();
  npcUi.sheet.tactics = /spadone/.test(await page.locator('[data-test=npc-tactics]').innerText());
  await shot(page, 'npc-combat', 'main');
  await page.locator('[data-test=npc-back]').click();
  await page.locator('[data-test=npc-card]').first().waitFor({ timeout: 30000 });
  npcUi.after = await npcCount(1);
  npcUi.firstCard = (await page.locator('[data-test=npc-card]').first().innerText()).replace(/\s+/g, ' ').trim();
  npcUi.emptyAfter = await page.locator('[data-test=npc-empty-state]').count();
  npcUi.mine = (await page.locator('[data-test=npc-library-mine]').innerText()).replace(/\s+/g, ' ').trim();
  await pickOption('npc-cr', 'Alto (GS 5+)');
  npcUi.high = await npcCount(0);
  await pickOption('npc-cr', 'Medio (GS 2 – 4)');
  npcUi.medium = await npcCount(1);
  await pickOption('npc-cr', 'Qualsiasi GS');
  await page.locator('[data-test=npc-fn-4]').click();
  npcUi.threats = await npcCount(0);
  await page.locator('[data-test=npc-fn-1]').click();
  npcUi.allies = await npcCount(1);
  await page.locator('[data-test=npc-fn-all]').click();
  await page.locator('[data-test=npc-search]').fill('cervo');
  npcUi.byPlace = await npcCount(1);
  await page.locator('[data-test=npc-search]').fill('');
  await shot(page, 'npcs', 'main');
  await page.locator('[data-test=npc-card]').first().locator('[data-test=npc-delete]').click();
  await page.locator('[data-test=npc-delete-yes]').click();
  npcUi.deleted = await npcCount(0);
  // From the monsters: "Crea PNG" on the Goblin opens the NPC editor with its statblock
  await page.goto(`${base}/monsters`);
  await page.locator('[data-test=monster-group]').first().waitFor({ timeout: 60000 });
  await page.locator('[data-test=monster-search]').fill('goblin');
  await page.locator('[data-test=monster-card]').filter({ has: page.locator('.rf-card-title', { hasText: /^Goblin$/ }) }).click();
  await page.locator('[data-test=monster-make-npc]').click();
  await page.locator('[data-test=npc-form-head]').waitFor({ timeout: 15000 });
  npcUi.fromMonster = await page.locator('[data-test=monster-form-name]').inputValue();
  await page.locator('[data-test=monster-form]').getByRole('button', { name: 'Annulla' }).click();
  results.push(`INFO npcs: ${JSON.stringify(npcUi)}`);
  if (!/^registro dei png$/i.test(npcUi.title) || npcUi.count !== 0 || npcUi.cards !== 0 || npcUi.starters !== 3
    || !npcUi.randomName || !npcUi.randomRole || !/^brannoc$/i.test(npcUi.sheet.name) || npcUi.sheet.role !== 'Locandiere'
    || !/alleati/i.test(npcUi.sheet.archetype) || !/amichevole/i.test(npcUi.sheet.attitude) || !/Locanda del Cervo/.test(npcUi.sheet.location)
    || !npcUi.sheet.personality || !npcUi.sheet.secrets || npcUi.sheet.faction !== 'Rete del Cervo' || !/CD base: 15/i.test(npcUi.sheet.social)
    || !/gilda/.test(npcUi.sheet.social) || !/Veterano/.test(npcUi.sheet.basedOn)
    || npcUi.sheet.weapons < 1 || npcUi.sheet.hp !== '57' || !npcUi.sheet.tactics
    || npcUi.after !== 1 || !/Brannoc .*Mio PNG/i.test(npcUi.firstCard) || !/Locanda del Cervo/.test(npcUi.firstCard) || npcUi.emptyAfter !== 0
    || !/1$/.test(npcUi.mine) || npcUi.high !== 0 || npcUi.medium !== 1 || npcUi.threats !== 0 || npcUi.allies !== 1 || npcUi.byPlace !== 1
    || npcUi.deleted !== 0 || npcUi.fromMonster !== 'Goblin') {
    throw new Error(`unexpected NPC page: ${JSON.stringify(npcUi)}`);
  }
  ok('NPC registry: no base statblock, empty cast with 3 statblocks, improvised NPC, the veteran made into Brannoc (sheet with dossier, social checks, secrets; combat view with weapons, table hit points, tactics), card with place and filters, deleted, "Crea PNG" from a monster');
  // Homebrew magic item: a new wondrous item with a rule the sheet applies (+1 AC), its detail, then deleted
  await page.goto(`${base}/magic-items`);
  await page.locator('[data-test=magic-group]').first().waitFor({ timeout: 60000 });
  await page.locator('[data-test=magic-new]').click();
  await page.locator('[data-test=magic-form]').waitFor({ timeout: 15000 });
  await page.locator('[data-test=magic-form-name]').fill('Amuleto di prova');
  await page.locator('[data-test=magic-form-subtitle]').fill('Oggetto meraviglioso, non comune');
  await page.locator('[data-test=magic-form-description]').fill('Un amuleto che **protegge** chi lo indossa.');
  await page.locator('[data-test=magic-add-effect]').click();
  await shot(page, 'magic-form', '[data-test=magic-form]');
  await page.locator('[data-test=magic-form-save]').click();
  await page.locator('[data-test=magic-detail-name]', { hasText: 'Amuleto di prova' }).waitFor({ timeout: 15000 });
  const magicUi = {
    onSheet: (await page.locator('[data-test=magic-on-sheet]').innerText()).trim(),
    text: (await page.locator('[data-test=magic-description]').innerText()).trim(),
    edit: await page.locator('[data-test=magic-edit]').count()
  };
  await shot(page, 'magic-homebrew', '[data-test=magic-detail]');
  await page.locator('[data-test=magic-delete]').click();
  await page.locator('[data-test=magic-delete-yes]').click();
  await page.locator('[data-test=magic-detail]').waitFor({ state: 'detached', timeout: 15000 });
  results.push(`INFO magic homebrew: ${JSON.stringify(magicUi)}`);
  if (!/\+1/.test(magicUi.onSheet) || !/protegge/.test(magicUi.text) || magicUi.edit !== 1) throw new Error(`unexpected Homebrew magic item: ${JSON.stringify(magicUi)}`);
  ok('magic items: a Homebrew wondrous item with +1 AC applied by the sheet, its detail, then deleted');
  }

  // ===== Part "play": characters, monsters and NPCs, campaigns, the virtual tabletop, dice, level up, sign-out =====
  if (part('play')) {
  //	On its own the part signs up and confirms the e-mail first (the account part checks how)
  if (SHARD === 'play') {
    await page.setViewportSize({ width: 1280, height: 900 });
    await page.goto(`${base}/account`);
    await page.getByText('Non hai un account? Registrati').click();
    await page.locator('input[type=email]').fill(email);
    await page.locator('input[type=password]').fill(throwawayCredential);
    await page.getByRole('button', { name: 'Registrati' }).click();
    await page.locator('[data-test=account-area]', { hasText: email }).waitFor({ timeout: 30000 });
    let confirmLink;
    for (let i = 0; i < 40 && !confirmLink; i++) {
      confirmLink = readFileSync('../../api.log', 'utf8').match(new RegExp(`for ${email.replace(/[.]/g, '\\.')}: (\\S+)`))?.[1];
      if (!confirmLink) await page.waitForTimeout(500);
    }
    if (!confirmLink) throw new Error('confirmation link not found in the API log');
    await page.goto(confirmLink);
    await page.locator('[data-test=confirm-email-ok]').waitFor({ timeout: 30000 });
    await page.goto(`${base}/feats`);
    await page.getByText('+ NUOVO TALENTO').waitFor({ timeout: 30000 });
    ok('play part: account signed up and confirmed');
  }

  // Character creation at phone width (375 px): edition order, every step of the 2024 wizard (overflow checked),
  // the interactive sheet (damage saved on its own, rests, tabs, PDF), a level up into a second class and the list
  await page.setViewportSize({ width: 375, height: 812 });
  await page.goto(`${base}/characters`);
  await page.locator('[data-test=characters-empty]').waitFor({ timeout: 30000 });
  characterAudits.push(await overflowOf(page, '/characters'));
  await page.locator('[data-test=characters-empty] a').click();
  await page.locator('[data-test=wizard-name]').waitFor({ timeout: 60000 });
  const wizardStep = async (name) => {
    await page.locator(`[data-test=wizard-step-${name}]`).waitFor({ timeout: 20000 });
    await page.waitForTimeout(300);
    characterAudits.push(await overflowOf(page, `wizard ${name}`));
  };
  const next = async () => { await page.locator('[data-test=wizard-next]').click(); await page.waitForTimeout(150); };
  const choose = async (test, text) => {
    await page.locator(`[data-test=${test}] [data-test=selector-value]`).first().click();
    await page.locator(`[data-test=${test}] [role=option]`, { hasText: text }).first().click();
  };
  const nextOption = (test) => page.locator(`[data-test=${test}] [data-test=selector-next]`).first().click();
  const pickFree = async (selector, count) => { for (let k = 0; k < count; k++) await page.locator(`${selector}:not(.selected):not([disabled])`).first().click(); };
  const counter = async (locator) => (await locator.innerText()).match(/(\d+)\s*\/\s*(\d+)/).slice(1).map(Number);

  await wizardStep('identity');
  await next();
  await page.locator('[data-test=wizard-error]').waitFor({ timeout: 5000 });
  // The name generator: names to pick from, one click fills the name
  await page.locator('[data-test=wizard-name-generate]').click();
  const suggested = (await page.locator('[data-test=name-suggestion]').first().innerText()).trim();
  if ((await page.locator('[data-test=name-suggestion]').count()) !== 6 || suggested.length < 3) throw new Error(`name suggestions missing: "${suggested}"`);
  await page.locator('[data-test=name-suggestion]').first().click();
  const picked = await page.locator('[data-test=wizard-name]').inputValue();
  if (picked !== suggested) throw new Error(`the picked name did not fill the field: "${picked}" instead of "${suggested}"`);
  ok('name generator: six names, a click fills the character name');
  await page.locator('[data-test=wizard-name]').fill('Eroe di prova');
  await choose('wizard-advancement', 'narrativa');
  await page.locator('[data-test=wizard-advancement-hint]', { hasText: 'master' }).waitFor({ timeout: 5000 });
  await choose('wizard-advancement', 'punti esperienza');
  await page.locator('[data-test=wizard-advancement-hint]', { hasText: 'accumulando' }).waitFor({ timeout: 5000 });
  // 2014: the race comes right after the identity, with the 2014 terms
  await choose('wizard-edition', '2014');
  await page.locator('[data-test=character-wizard][data-ruleset="1"]').waitFor({ timeout: 30000 });
  await next();
  await wizardStep('species');
  const step2014 = (await page.locator('[data-test=wizard-step-title]').innerText()).trim();
  await page.locator('[data-test=wizard-racial-increases]').waitFor({ timeout: 10000 });
  await page.locator('[data-test=wizard-back]').click();
  await choose('wizard-edition', '2024');
  await page.locator('[data-test=character-wizard][data-ruleset="2"]').waitFor({ timeout: 30000 });
  await next();

  await wizardStep('class');
  const step2024 = (await page.locator('[data-test=wizard-step-title]').innerText()).trim();
  await choose('wizard-class', /^Mago$/);
  await page.locator('[data-test=wizard-class-panel]', { hasText: 'Mago' }).waitFor({ timeout: 15000 });
  await next();
  await page.locator('[data-test=wizard-error]').waitFor({ timeout: 5000 });
  // The preselected background is not "known" before its step: Insight (Acolyte) can be picked for the class
  const knownBeforeBackground = await page.locator('[data-test=wizard-skill] .rf-wizard-pill.known').count();
  await page.locator('[data-test=wizard-skill-option]', { hasText: 'Intuizione' }).click();
  await pickFree('[data-test=wizard-skill-option]', 1);
  await next();

  await wizardStep('background');
  await choose('wizard-background', /^Accolito$/);
  // Acolyte grants Insight: the class pick is given back and chosen again in this step
  await page.locator('[data-test=wizard-class-skill-fix]').waitFor({ timeout: 10000 });
  await next();
  await page.locator('[data-test=wizard-error]').waitFor({ timeout: 5000 });
  await pickFree('[data-test=wizard-skill-fix-option]', 1);
  const fixGone = await page.locator('[data-test=wizard-class-skill-fix]').count();
  if (knownBeforeBackground !== 0 || fixGone !== 0) throw new Error(`skill overlap not handled: known before background=${knownBeforeBackground} fix still shown=${fixGone}`);
  ok('wizard skills: the preselected background does not lock class skills, an overlap is re-picked in the background step');
  // The backstory assistant: an idea of the player, an answer that builds on it (the rule-based assistant in automated
  // browsers), the answer added to the story and the personality filled from the conversation
  await page.locator('[data-test=background-chat-input]').fill('Mio fratello Aldric è sparito nella foresta e la mia famiglia mi incolpa.');
  await page.locator('[data-test=background-chat-send]').click();
  await page.locator('[data-test=background-msg-assistant]').first().waitFor({ timeout: 15000 });
  const assistantAnswer = (await page.locator('[data-test=background-msg-assistant]').first().innerText()).trim();
  if (!/Aldric/.test(assistantAnswer) || !assistantAnswer.includes('?')) throw new Error(`the assistant did not build on the idea: ${assistantAnswer}`);
  // Which assistant answers is always shown, on the bar and on each answer
  const engineBar = (await page.locator('[data-test=background-engine-active]').innerText()).trim();
  const engineTag = (await page.locator('[data-test=background-msg-engine]').first().innerText()).trim();
  if (!/semplice/i.test(engineBar) || !/semplice/i.test(engineTag)) throw new Error(`the answering assistant is not shown: bar="${engineBar}" answer="${engineTag}"`);
  await page.locator('[data-test=background-msg-use]').first().click();
  await page.locator('[data-test=background-fill]').click();
  await page.locator('[data-test=background-notice]').waitFor({ timeout: 15000 });
  await shot(page, 'wizard-backstory-chat', '[data-test=background-assistant]');
  ok('wizard background: the assistant answers the player\'s idea, its answer goes into the story');
  await page.locator('[data-test=wizard-feat-list]').waitFor({ timeout: 15000 });
  await nextOption('wizard-feat-list');
  await nextOption('wizard-feat-ability');
  await next();

  await wizardStep('species');
  await choose('wizard-species', /^Nano$/);
  await page.locator('[data-test=wizard-species-panel]').waitFor({ timeout: 15000 });
  await next();

  await wizardStep('abilities');
  await page.locator('[data-test=wizard-suggested]').click();
  await next();

  await wizardStep('progression');
  await next();

  await wizardStep('languages');
  const [, languageChoices] = await counter(page.locator('[data-test=wizard-language-count]'));
  await pickFree('[data-test=wizard-language]', languageChoices);
  await next();

  await wizardStep('equipment');
  const previewAc = (await page.locator('[data-test=wizard-preview-ac]').innerText()).trim();
  // Leaving the wizard (a link to the compendium) and coming back restores the draft at the same step
  await page.goto(`${base}/backgrounds`);
  await page.getByText('Accolito').first().waitFor({ timeout: 30000 });
  await page.goto(`${base}/characters/new`);
  await page.locator('[data-test=wizard-draft]').waitFor({ timeout: 60000 });
  await wizardStep('equipment');
  const draftAc = (await page.locator('[data-test=wizard-preview-ac]').innerText()).trim();
  if (draftAc !== previewAc) throw new Error(`the wizard draft was not restored: AC ${draftAc} vs ${previewAc}`);
  ok('wizard draft: leaving for the compendium and coming back keeps the choices and the step');
  await next();

  await wizardStep('spells');
  await next();
  await page.locator('[data-test=wizard-error]').waitFor({ timeout: 5000 });
  let chosenSpells = 0;
  for (const picker of await page.locator('[data-test=spell-picker]').all()) {
    const [have, want] = await counter(picker.locator('.rf-wizard-counter'));
    for (let k = have; k < want; k++) await picker.locator('button:not(.rf-spell-info):not(.selected):not([disabled])').first().click();
    chosenSpells += want;
  }
  await next();

  await wizardStep('details');
  const assistedStory = (await page.locator('[data-test=wizard-detail-backstory]').inputValue()).trim();
  if (!assistedStory.includes('Eroe di prova')) throw new Error(`the assistant's answer did not reach the details: ${assistedStory}`);
  ok('wizard details: the answer added in the background step fills the backstory');
  await page.locator('[data-test=wizard-suggest-all]').click();
  const suggestedTraits = (await page.locator('[data-test=wizard-detail-traits]').inputValue()).trim();
  const suggestedStory = (await page.locator('[data-test=wizard-detail-backstory]').inputValue()).trim();
  if (suggestedTraits.length < 10 || !suggestedStory.includes('Eroe di prova')) throw new Error(`the suggestions did not fill the details: ${suggestedTraits} | ${suggestedStory}`);
  ok('wizard details: "suggest" fills traits and a backstory that names the character');
  await next();
  await wizardStep('summary');
  const summaryAc = (await page.locator('[data-test=summary-ac]').innerText()).trim();
  const summaryHp = (await page.locator('[data-test=summary-hp]').innerText()).trim();
  await page.locator('[data-test=wizard-forge]').click();

  // The sheet: computed like the summary, the hit points change and are saved without a save button
  await page.locator('[data-test=character-sheet]').waitFor({ timeout: 30000 });
  await page.waitForTimeout(500);
  characterAudits.push(await overflowOf(page, 'sheet'));
  const sheetName = (await page.locator('[data-test=sheet-name]').innerText()).trim();
  const sheetAc = (await page.locator('[data-test=sheet-ac]').innerText()).trim();
  const sheetSenses = (await page.locator('[data-test=sheet-senses]').innerText()).replace(/\s+/g, ' ').trim();
  const sheetHp = (await page.locator('[data-test=sheet-hp]').innerText()).trim();
  // Advancement type: chosen in the wizard only (no switch on the sheet); XP-based shows the bar, 300 XP make level 2 ready
  await page.locator('[data-test=sheet-xp]').waitFor({ timeout: 10000 });
  const milestoneXpBar = await page.locator('[data-test^=sheet-advancement]').count();
  await page.locator('[data-test=sheet-xp-amount]').fill('300');
  await page.locator('[data-test=sheet-xp-amount]').press('Tab');
  await page.locator('[data-test=sheet-xp-add]').click();
  const xpValue = (await page.locator('[data-test=sheet-xp-value]').innerText()).trim();
  const levelUpReady = await page.locator('[data-test=sheet-levelup].rf-pulse').count();
  if (milestoneXpBar !== 0 || xpValue !== '300 / 300' || levelUpReady !== 1) throw new Error(`advancement type: switches on the sheet=${milestoneXpBar} xp=${xpValue} ready=${levelUpReady}`);
  ok('advancement type: chosen in the wizard (hint for each), no switch on the sheet; XP-based shows the bar and highlights the level up at 300 XP');
  // Class resources computed on their own: the wizard's Arcane Recovery, spent with "use" and back after a long rest
  const classResources = await page.locator('[data-test=sheet-class-resource]').allInnerTexts();
  await page.locator('[data-test=sheet-class-resource-use]').first().click();
  const resourceSpent = await page.locator('[data-test=sheet-class-resource-use][disabled]').count();
  if (!/Recupero Arcano/.test(classResources.join('|')) || resourceSpent !== 1) throw new Error(`class resources: ${JSON.stringify(classResources)} spent=${resourceSpent}`);
  await page.locator('[data-test=sheet-hp-amount]').fill('3');
  await page.locator('[data-test=sheet-hp-amount]').press('Tab');
  await page.locator('[data-test=sheet-damage]').click();
  await page.locator('[data-test=sheet-save-status]', { hasText: 'Salvato' }).waitFor({ timeout: 15000 });
  await page.reload();
  await page.locator('[data-test=character-sheet]').waitFor({ timeout: 60000 });
  const afterReload = (await page.locator('[data-test=sheet-hp-current]').innerText()).trim();
  const xpAfterReload = (await page.locator('[data-test=sheet-xp-value]').innerText()).trim();
  if (xpAfterReload !== '300 / 300') throw new Error(`the advancement type or the XP were not saved: ${xpAfterReload}`);
  // Heroic inspiration: the star and the label on the same middle line
  const inspiration = await page.evaluate(() => {
    const button = document.querySelector('[data-test=sheet-inspiration]');
    const mid = (el) => { const r = el.getBoundingClientRect(); return r.top + r.height / 2; };
    return { star: mid(button.querySelector('svg')), label: mid(button.querySelector('span')), button: mid(button) };
  });
  results.push(`INFO inspiration: star ${(inspiration.star - inspiration.button).toFixed(1)}px, label ${(inspiration.label - inspiration.button).toFixed(1)}px from the middle`);
  if (Math.abs(inspiration.star - inspiration.button) > 1 || Math.abs(inspiration.label - inspiration.button) > 1.5) throw new Error(`inspiration not aligned: ${JSON.stringify(inspiration)}`);
  // Portrait: choosing a picture opens the crop; dragged and zoomed, it is saved as a square JPEG
  await page.setViewportSize({ width: 1280, height: 900 });
  const picture = await page.screenshot({ clip: { x: 0, y: 0, width: 900, height: 500 } });
  await page.locator('[data-test=sheet-portrait-upload] input[type=file]').setInputFiles({ name: 'ritratto.png', mimeType: 'image/png', buffer: picture });
  await page.locator('[data-test=portrait-crop]').waitFor({ timeout: 15000 });
  const frame = await page.locator('[data-test=portrait-crop-frame]').boundingBox();
  await page.mouse.move(frame.x + 128, frame.y + 128);
  await page.mouse.down();
  await page.mouse.move(frame.x + 64, frame.y + 128, { steps: 4 });
  await page.mouse.up();
  await page.locator('[data-test=portrait-crop-zoom]').fill('150');
  const cropStyle = await page.locator('[data-test=portrait-crop-frame]').getAttribute('style');
  await shot(page, 'portrait-crop', '[data-test=portrait-crop]');
  await page.locator('[data-test=portrait-crop-save]').click();
  await page.locator('[data-test=portrait-crop]').waitFor({ state: 'detached', timeout: 15000 });
  const portraitStyle = await page.locator('[data-test=sheet-portrait]').getAttribute('style');
  const portraitSize = await page.evaluate(async (style) => {
    const src = style.match(/url\(["']?(data:[^"')]+)/)[1];
    const img = new Image();
    await new Promise((r) => { img.onload = r; img.src = src; });
    return `${img.naturalWidth}x${img.naturalHeight}`;
  }, portraitStyle ?? '');
  await shot(page, 'sheet-hero', '.rf-hero');
  results.push(`INFO portrait: crop ${cropStyle?.match(/background-position:[^;]+/)?.[0]}, saved ${portraitSize}`);
  if (!/background-position: [0-9]+% 50%/.test(cropStyle ?? '') || /background-position: 50% 50%/.test(cropStyle ?? '') || portraitSize !== '320x320') throw new Error(`portrait crop: ${cropStyle} -> ${portraitSize}`);
  ok('portrait: a new picture opens the crop (drag and zoom), the sheet keeps the 320 px square; inspiration star and label aligned');
  await page.locator('[data-test=sheet-long-rest]').click();
  await page.locator('[data-test=sheet-long-rest-done]').click();
  const afterRest = (await page.locator('[data-test=sheet-hp-current]').innerText()).trim();
  const resourceBack = await page.locator('[data-test=sheet-class-resource-use]:not([disabled])').count();
  if (resourceBack !== 1) throw new Error('the long rest did not give back the class resource');
  ok('class resources: Arcane Recovery listed on its own, spent with "use", recovered by a long rest');
  // Turn summary with the edition's actions; death saving throws rolled by the sheet at 0 hit points
  const turn = (await page.locator('[data-test=sheet-turn]').innerText()).replace(/\s+/g, ' ');
  await shot(page, 'sheet-turn', '[data-test=sheet-turn]');
  // The sheet on a phone: the stats, the hit point controls and the turn
  await page.setViewportSize({ width: 390, height: 844 });
  await page.waitForTimeout(300);
  await shot(page, 'phone-stats', '[data-test=sheet-stats]');
  await shot(page, 'phone-hp', '[data-test=sheet-hp-box]');
  await page.setViewportSize({ width: 1280, height: 900 });
  const damage = async (value) => {
    await page.locator('[data-test=sheet-hp-amount]').fill(String(value));
    await page.locator('[data-test=sheet-hp-amount]').press('Tab');
    await page.locator('[data-test=sheet-damage]').click();
  };
  // Down to exactly 0, then a hit at 0 is a failed death save
  await damage(Number(sheetHp));
  await damage(1);
  const failuresAfterHit = await page.locator('[data-test=sheet-death-saves] .rf-death-box.fail.on').count();
  const hitNote = (await page.locator('[data-test=sheet-death-note]').innerText()).trim();
  await page.locator('[data-test=sheet-death-roll]').click();
  // The result shows on the sheet only after the dice have landed
  const marksWhileRolling = await page.locator('[data-test=sheet-death-saves] .rf-death-box.on').count();
  await page.locator('[data-test=dice-total]').filter({ hasNotText: '…' }).waitFor({ timeout: 5000 });
  await page.waitForTimeout(300);
  if (marksWhileRolling !== 1) throw new Error(`the death save result appeared before the dice landed (${marksWhileRolling} marks)`);
  const deathMarked = await page.locator('[data-test=sheet-death-saves] .rf-death-box.on').count();
  const revived = await page.locator('[data-test=sheet-death-saves]').count() === 0;
  // Damage of at least the maximum at 0 hit points: instant death
  let instantDeath = 'revived';
  if (!revived) {
    await damage(Number(sheetHp));
    instantDeath = (await page.locator('[data-test=sheet-death-note]').innerText()).trim();
  }
  await page.locator('[data-test=sheet-long-rest]').click();
  await page.locator('[data-test=sheet-long-rest-done]').click();
  if (!/Attacco/.test(turn) || !/Magia/.test(turn) || !/Colpo senz'armi/.test(turn) || !/Azione bonus/i.test(turn) || (!revived && deathMarked < 2)) throw new Error(`turn summary or death saves: turn="${turn.slice(0, 200)}" marked=${deathMarked} revived=${revived}`);
  if (failuresAfterHit !== 1 || !/fallimento/i.test(hitNote) || (!revived && !/Morte istantanea/.test(instantDeath))) throw new Error(`damage at 0 hit points: failures=${failuresAfterHit} note="${hitNote}" death="${instantDeath}"`);
  ok('turn summary with the 2024 actions; a hit at 0 HP is a failed death save, the roll marks its result after the dice land, massive damage kills');

  const tabs = {};
  for (const tab of ['spells', 'inventory', 'features', 'notes', 'overview']) {
    await page.locator(`[data-test=sheet-tab-${tab}]`).click();
    await page.waitForTimeout(300);
    characterAudits.push(await overflowOf(page, `sheet ${tab}`));
    if (tab === 'notes') {
      await page.locator('[data-test=sheet-adjustments] summary').click();
      await shot(page, 'sheet-mods', '[data-test=sheet-adjustments]');
    }
    if (tab === 'features') {
      await page.setViewportSize({ width: 390, height: 844 });
      await page.waitForTimeout(300);
      await shot(page, 'phone-resources', '.rf-res-form');
      await page.setViewportSize({ width: 1280, height: 900 });
    }
    if (tab === 'spells') {
      await shot(page, 'sheet-spells', '[data-test=sheet-spellcasting]');
      tabs.spells = await page.locator('[data-test=sheet-spells] a').count();
      // Casting from the spell: its details with the slot choice, the slot is spent and the details close
      const fullBefore = await page.locator('[data-test=sheet-slots] .rf-slot-dot.full').count();
      await page.locator('[data-test=sheet-spells][data-level="1"] a').first().click();
      await page.locator('[data-test=spell-detail-modal]').waitFor({ timeout: 15000 });
      await page.locator('[data-test=spell-cast-slot-1]').click();
      await page.locator('[data-test=spell-detail-modal]').waitFor({ state: 'detached', timeout: 5000 });
      tabs.slots = `${fullBefore}->${await page.locator('[data-test=sheet-slots] .rf-slot-dot.full').count()}`;
      await page.locator('[data-test=sheet-spells] a').first().click();
      await page.locator('[data-test=spell-cast-cantrip]').waitFor({ timeout: 15000 });
      await page.locator('[data-test=spell-detail-close]').click();
      // After the long rest the wizard can change the prepared spells; the spellbook gets the free spells of level 1
      tabs.changes = (await page.locator('[data-test=sheet-book-changes]').first().innerText()).trim();
      await page.locator('[data-test=sheet-book-open]').first().click();
      await page.locator('[data-test=spell-book]').waitFor({ timeout: 5000 });
      await page.locator('[data-test=spell-book-tab-book]').click();
      const freeBefore = await page.locator('[data-test=spell-book-add]').filter({ hasText: 'Scrivi' }).count();
      const addButton = page.locator('[data-test=spell-book-add]').first();
      const addInfo = await addButton.evaluate((el) => `${el.outerHTML.slice(0, 160)} rect=${JSON.stringify(el.getBoundingClientRect())} vh=${innerHeight}`);
      await addButton.click();
      await page.waitForTimeout(300);
      if (await page.locator('[data-test=spell-book]').count() === 0) throw new Error(`the spellbook closed after "write": ${addInfo}`);
      await page.locator('[data-test=spell-book-save]').click();
      await page.locator('[data-test=spell-book]').waitFor({ state: 'detached', timeout: 15000 });
      tabs.spellbook = freeBefore > 0 ? 'written' : 'none';
    }
    if (tab === 'inventory') {
      tabs.items = await page.locator('[data-test=sheet-item]').count();
      // A Ring of Protection from the rules: worn and attuned it adds 1 to AC
      await page.locator('[data-test=sheet-magic-add]').click();
      await page.locator('[data-test=magic-template]').selectOption('ring-of-protection');
      await page.locator('[data-test=magic-save]').click();
      const ring = page.locator('[data-test=sheet-item]', { hasText: 'Anello di Protezione' });
      // The dice tray of the earlier rolls floats over the bottom of the page: closed first
      if (await page.locator('[data-test=sheet-last-roll]').count() > 0) await page.locator('[data-test=sheet-last-roll] .rf-dice-tray-close').click();
      await ring.locator('[data-test=sheet-item-equip]').click();
      await page.locator('[data-test=sheet-item]', { hasText: 'Anello di Protezione' }).locator('[data-test=sheet-item-attune]').click();
      tabs.ringAc = (await page.locator('[data-test=sheet-ac]').innerText()).trim();
      tabs.attunement = (await page.locator('[data-test=sheet-attunement]').innerText()).trim();
      // Two hands: with a greatsword in hand the shield does not fit, and the sheet says why
      while (await page.locator('[data-test=sheet-item-equip].on').count() > 0) await page.locator('[data-test=sheet-item-equip].on').first().click();
      // Adding from the compendium asks whether to buy it: given for free here
      const addItem = async (name, buy = false) => {
        await page.locator('[data-test=sheet-item-search]').fill(name);
        await page.locator('[data-test=sheet-item-result]', { hasText: new RegExp(`^${name} ·`) }).first().click();
        await page.locator('[data-test=sheet-purchase]').waitFor({ timeout: 5000 });
        if (!buy) await page.locator('[data-test=sheet-purchase-buy]').uncheck();
        await page.locator('[data-test=sheet-purchase-confirm]').click();
      };
      // A torch bought from the purse (its price paid, change included), then used up
      const purse = async () => {
        const v = async (c) => Number(await page.locator(`[data-test=sheet-coin-${c}]`).inputValue());
        return (await v('cp')) + 10 * (await v('sp')) + 50 * (await v('ep')) + 100 * (await v('gp')) + 1000 * (await v('pp'));
      };
      const purseBefore = await purse();
      await addItem('Torcia', true);
      tabs.torchPaid = purseBefore - await purse();
      const torch = page.locator('[data-test=sheet-item]', { hasText: /^Torcia/ });
      tabs.torchUse = await torch.locator('[data-test=sheet-item-use]').count();
      await torch.locator('[data-test=sheet-item-use]').click();
      tabs.torchLeft = await page.locator('[data-test=sheet-item]', { hasText: /^Torcia/ }).count();
      await addItem('Spadone');
      await addItem('Scudo');
      await page.locator('[data-test=sheet-item]', { hasText: /^Spadone/ }).locator('[data-test=sheet-item-equip]').click();
      await page.locator('[data-test=sheet-item]', { hasText: /^Scudo/ }).locator('[data-test=sheet-item-equip]').click();
      tabs.hands = (await page.locator('[data-test=sheet-equip-error]').innerText({ timeout: 5000 })).replace(/\s+/g, ' ').trim();
      tabs.shieldOn = await page.locator('[data-test=sheet-item]', { hasText: /^Scudo/ }).locator('[data-test=sheet-item-equip].on').count();
      // Forty greatswords: over the carrying capacity, a notice explains what it means; back to one, the warning goes
      const greatsword = page.locator('[data-test=sheet-item]', { hasText: /^Spadone/ });
      for (let i = 0; i < 39; i++) await greatsword.locator('button[aria-label="+1"]').click();
      await page.locator('[data-test=sheet-encumbrance-notice]').waitFor({ timeout: 5000 });
      tabs.overload = (await page.locator('[data-test=sheet-encumbrance-notice]').innerText()).replace(/\s+/g, ' ').trim();
      await shot(page, 'sheet-encumbrance', 'main');
      await page.locator('[data-test=sheet-encumbrance-close]').click();
      for (let i = 0; i < 39; i++) await greatsword.locator('button[aria-label="−1"]').click();
      tabs.overloadAfter = await page.locator('[data-test=sheet-encumbrance]').count();
      // A Wand of Magic Missiles worn: its spell appears among the spells and a cast spends a charge
      await page.locator('[data-test=sheet-magic-add]').click();
      await page.locator('[data-test=magic-template]').selectOption('wand-of-magic-missiles');
      await page.locator('[data-test=magic-save]').click();
      await page.locator('[data-test=sheet-item]', { hasText: /missili magici/i }).locator('[data-test=sheet-item-equip]').click();
      await page.locator('[data-test=sheet-tab-spells]').click();
      await page.locator('[data-test=sheet-item-spell]').first().click();
      await page.locator('[data-test=spell-cast-item]').click();
      await page.locator('[data-test=sheet-tab-inventory]').click();
      tabs.wand = `${await page.locator('[data-test=sheet-item]', { hasText: /missili magici/i }).locator('.rf-slot-dot.full').count()}`;
    }
  }
  // Sharing the character: the dialog adds people by e-mail and says when no account has that address
  await page.locator('[data-test=sheet-share]').click();
  await page.locator('[data-test=sheet-share-dialog] [data-test=share-email]').fill('nobody@example.com');
  await page.locator('[data-test=sheet-share-dialog] [data-test=share-add]').click();
  const shareError = (await page.locator('[data-test=sheet-share-dialog] [data-test=share-error]').innerText({ timeout: 15000 })).trim();
  await page.locator('[data-test=sheet-share-dialog] button', { hasText: /chiudi/i }).click();
  if (!/Nessun account/.test(shareError)) throw new Error(`sharing with an unknown address: "${shareError}"`);
  ok('character sharing: the dialog adds people by e-mail and explains an unknown address');
  const sheetUrl = page.url();
  // Ready-made heroes: six for the edition in the first step of a new character; picking one fills every step and opens the
  // summary with the character complete (not saved: the draft stays in the browser)
  await page.goto(`${base}/characters/new`);
  await page.locator('[data-test=wizard-hero]').first().waitFor({ timeout: 60000 });
  const heroCount = await page.locator('[data-test=wizard-hero]').count();
  const heroName = (await page.locator('[data-test=wizard-hero] strong').first().innerText()).trim();
  await page.locator('[data-test=wizard-hero]').first().click();
  await page.locator('[data-test=summary-ac]').waitFor({ timeout: 15000 });
  const heroReady = await page.locator('[data-test=wizard-forge]').isEnabled();
  await shot(page, 'wizard-hero', 'main');
  if (heroCount !== 6 || !heroReady) throw new Error(`unexpected ready-made heroes: ${JSON.stringify({ heroCount, heroName, heroReady })}`);
  ok(`ready-made heroes: 6 to pick from, "${heroName}" fills every step and can be saved at once`);
  // Campaigns: a new campaign makes its creator the master, with the invite link; the character joins the table
  await page.goto(`${base}/campaigns`);
  await page.locator('[data-test=campaign-new]').click();
  await page.locator('[data-test=campaign-name]').fill('Tavola di prova');
  await page.locator('[data-test=campaign-create]').click();
  await page.locator('[data-test=campaign-title]', { hasText: 'Tavola di prova' }).waitFor({ timeout: 30000 });
  const campaignUrl = page.url();
  const campaignUi = {
    role: (await page.locator('[data-test=campaign-role]').innerText()).trim(),
    link: (await page.locator('[data-test=campaign-link-url]').inputValue()).includes('/campaigns/join/'),
  };
  await page.locator('[data-test=campaign-tab-characters]').click();
  await pickOption('campaign-bring-select', 'Eroe di prova');
  await page.locator('[data-test=campaign-bring-add]').click();
  await page.locator('[data-test=campaign-character]', { hasText: 'Eroe di prova' }).waitFor({ timeout: 15000 });
  await shot(page, 'campaign-characters', '[data-test=campaign-characters]');
  // The whole card opens the sheet (no "open" button), taking out is a small action on it
  campaignUi.cardButtons = await page.locator('[data-test=campaign-character] .btn').count();
  await page.locator('[data-test=campaign-character]').click({ position: { x: 24, y: 64 } });
  // Opened from the campaign: the way back to its characters goes with it
  await page.waitForURL(/\/characters\/[0-9a-f-]+\?back=campaigns/, { timeout: 15000 });
  campaignUi.backToCampaign = (await page.locator('[data-test=sheet-back]').getAttribute('href')) || '';
  if (!/^campaigns\/[0-9a-f-]+\?tab=characters$/.test(campaignUi.backToCampaign)) throw new Error(`unexpected way back: ${campaignUi.backToCampaign}`);
  campaignUi.cardOpens = true;
  // The list of characters shows the campaign on the card, with edit and delete
  await page.goto(`${base}/characters`);
  await page.locator('[data-test=character-campaign]', { hasText: 'Tavola di prova' }).waitFor({ timeout: 30000 });
  campaignUi.listActions = await page.locator('[data-test=character-card]', { hasText: 'Eroe di prova' }).locator('[data-test=character-edit], [data-test=character-delete]').count();
  await shot(page, 'characters-list', '[data-test=characters-grid]');
  // Deactivated, the character stays at the table marked as inactive; activated again for the encounter
  await openCampaign(page, campaignUrl);
  await page.locator('[data-test=campaign-tab-characters]').click();
  await page.locator('[data-test=campaign-character-active]').click();
  await page.locator('[data-test=campaign-character-inactive]').waitFor({ timeout: 15000 });
  await shot(page, 'campaign-characters-inactive', '[data-test=campaign-characters]');
  await page.locator('[data-test=campaign-character-active]').click();
  await page.locator('[data-test=campaign-character-inactive]').waitFor({ state: 'detached', timeout: 15000 });
  campaignUi.toggled = true;
  await page.locator('[data-test=campaign-tab-content]').click();
  campaignUi.share = await page.locator('[data-test=campaign-share]').count();
  // The shared journal: a page written by the master
  await page.locator('[data-test=campaign-tab-notes]').click();
  await page.locator('[data-test=campaign-note-new]').click();
  await page.locator('[data-test=campaign-note-title]').fill('Sessione 1');
  // Typing @ offers the campaign's characters; the master's secrets go in their own box
  await page.locator('[data-test=campaign-note-body]').fill('Il gruppo parte da Valdoras con ');
  await page.locator('[data-test=campaign-note-body]').press('End');
  await page.keyboard.type('@');
  await page.locator('[data-test=mention-option]').first().waitFor({ timeout: 15000 }).catch(async (error) => {
    // What the page knows when no suggestion shows: the mentions of the campaign and the field
    const probe = await page.evaluate(async (apiBase) => {
      const token = JSON.parse(localStorage.getItem('realmforge.auth') ?? '{}').AccessToken;
      const id = location.pathname.split('/').pop();
      const res = await fetch(`${apiBase}/api/campaigns/${id}/mentions?lang=2`, { headers: { Authorization: `Bearer ${token}` } });
      const box = document.querySelector('[data-test=campaign-note-body]');
      return { status: res.status, body: (await res.text()).slice(0, 300), value: box?.value, caret: box?.selectionStart, tag: box?.tagName, mention: typeof window.rfMention };
    }, 'http://localhost:5080').catch(e => ({ probeError: String(e) }));
    throw new Error(`no mention suggestions: ${JSON.stringify(probe)} | ${error.message.split('\n')[0]}`);
  });
  await page.locator('[data-test=mention-option]').first().click();
  await page.locator('[data-test=campaign-note-secret]').fill('Valdoras è già caduta.');
  await page.locator('[data-test=campaign-note-save]').click();
  await page.locator('[data-test=campaign-note]', { hasText: 'Sessione 1' }).waitFor({ timeout: 15000 });
  campaignUi.mentions = await page.locator('[data-test=campaign-note-text] .rf-mention').count();
  campaignUi.secrets = await page.locator('[data-test=campaign-note-secret-view]').count();
  campaignUi.notes = await page.locator('[data-test=campaign-note]').count();
  campaignUi.noteKinds = (await page.locator('[data-test=campaign-notes-kinds] .rf-pill-btn').allInnerTexts()).map((t) => t.trim()).join(',');
  await shot(page, 'campaign-notes', 'main');
  // The audio prepared away from the table: a short wav uploaded from this device, kept by the campaign
  await page.locator('[data-test=campaign-tab-audio]').click();
  await page.locator('[data-test=sounds-empty]').waitFor({ timeout: 15000 });
  await page.locator('[data-test=sound-src-file]').click();
  const wav = Buffer.alloc(44 + 8000);
  wav.write('RIFF', 0, 'latin1'); wav.writeUInt32LE(36 + 8000, 4); wav.write('WAVE', 8, 'latin1'); wav.write('fmt ', 12, 'latin1');
  wav.writeUInt32LE(16, 16); wav.writeUInt16LE(1, 20); wav.writeUInt16LE(1, 22); wav.writeUInt32LE(8000, 24); wav.writeUInt32LE(8000, 28); wav.writeUInt16LE(1, 32); wav.writeUInt16LE(8, 34);
  wav.write('data', 36, 'latin1'); wav.writeUInt32LE(8000, 40); wav.fill(128, 44);
  await page.locator('[data-test=sound-drop] input[type=file]').setInputFiles({ name: 'Pioggia.wav', mimeType: 'audio/wav', buffer: wav });
  await page.locator('[data-test=sound-effect]').click();
  await page.locator('[data-test=sound-add]').click();
  const audioRow = page.locator('[data-test=sound-row]', { hasText: 'Pioggia' });
  await audioRow.waitFor({ timeout: 15000 });
  campaignUi.audio = { row: (await audioRow.innerText()).replace(/\s+/g, ' ').trim(), count: (await page.locator('[data-test=sounds-count]').innerText()).trim() };
  await shot(page, 'campaign-audio', 'main');
  if (!/Effetto 1×/i.test(campaignUi.audio.row) || !/File · 80%/.test(campaignUi.audio.row) || campaignUi.audio.count !== '1') throw new Error(`unexpected campaign audio: ${JSON.stringify(campaignUi.audio)}`);
  ok('campaign audio: a wav file uploaded from the campaign page as a one-shot effect, listed with its source and volume');
  // The game clock: an hour on from 08:00 of day 1
  await page.locator('[data-test=campaign-tab-overview]').click();
  await page.locator('[data-test=clock-hour]').click();
  await page.locator('[data-test=clock-now]', { hasText: '09:00' }).waitFor({ timeout: 15000 });
  campaignUi.clock = (await page.locator('[data-test=clock-now]').innerText()).trim();
  // A shop opened to the players, a free item on sale at the list price
  await page.locator('[data-test=campaign-tab-shops]').click();
  await page.locator('[data-test=shop-new]').click();
  await page.locator('[data-test=shop-name-it]').fill('Emporio');
  await page.locator('[data-test=shop-open]').check();
  await page.locator('[data-test=shop-save]').click();
  await page.locator('[data-test=shop]').waitFor({ timeout: 15000 });
  await page.locator('[data-test=shop-free]').click();
  await page.locator('[data-test=shop-free-name]').fill('Mappa del tesoro');
  await page.locator('[data-test=shop-free-price]').fill('25');
  await page.locator('[data-test=shop-free-save]').click();
  await page.locator('[data-test=shop-item]').waitFor({ timeout: 15000 });
  campaignUi.shopCost = (await page.locator('[data-test=shop-item-cost]').first().innerText()).trim();
  await shot(page, 'campaign-shops', 'main');
  // The party's chest: a gem put in, its value shown
  await page.locator('[data-test=campaign-tab-treasure]').click();
  await page.locator('[data-test=treasure-free]').click();
  await page.locator('[data-test=treasure-free-name]').fill('Rubino');
  await page.locator('[data-test=treasure-free-value]').fill('50');
  await page.locator('[data-test=treasure-free-save]').click();
  await page.locator('[data-test=treasure-item]').waitFor({ timeout: 15000 });
  campaignUi.treasure = (await page.locator('[data-test=treasure-item]').first().innerText()).replace(/\s+/g, ' ').trim();
  await shot(page, 'campaign-treasure', 'main');
  // Progress clocks and factions: a clock filled twice, a faction made friendlier
  await page.locator('[data-test=campaign-tab-progress]').click();
  await page.locator('[data-test=clock-name]').fill('Il rituale');
  await page.locator('[data-test=clock-add]').click();
  await page.locator('[data-test=clock]').waitFor({ timeout: 15000 });
  for (let step = 0; step < 2; step++) {
    await page.locator('[data-test=clock-plus]').first().click();
    await page.waitForFunction((n) => document.querySelector('[data-test=clock-filled]')?.textContent?.trim().startsWith(`${n} `), step + 1, { timeout: 15000 });
  }
  await page.locator('[data-test=faction-name]').fill('Gilda dei ladri');
  await page.locator('[data-test=faction-add]').click();
  await page.locator('[data-test=faction]').waitFor({ timeout: 15000 });
  await page.locator('[data-test=faction-plus]').first().click();
  await page.locator('[data-test=faction-prices]').waitFor({ timeout: 15000 });
  campaignUi.progress = {
    clock: (await page.locator('[data-test=clock-filled]').first().innerText()).replace(/\s+/g, ' ').trim(),
    standing: (await page.locator('[data-test=faction-standing]').first().innerText()).trim()
  };
  await shot(page, 'campaign-progress', 'main');
  // The map of bonds: the faction tied to an NPC written by name, in secret (the master's eyes only)
  await page.locator('[data-test=campaign-tab-bonds]').click();
  await page.locator('[data-test=bonds-empty]').waitFor({ timeout: 15000 });
  await page.locator('[data-test=bond-new]').click();
  const bondSelects = page.locator('[data-test=bond-form] .rf-custom-select-wrapper');
  await bondSelects.nth(0).locator('.rf-custom-select-trigger').click();
  await bondSelects.nth(0).locator('.rf-custom-select-option', { hasText: 'Gilda dei ladri' }).click();
  await bondSelects.nth(1).locator('.rf-custom-select-trigger').click();
  await bondSelects.nth(1).locator('.rf-custom-select-option', { hasText: 'Debito' }).click();
  await bondSelects.nth(2).locator('.rf-custom-select-trigger').click();
  await bondSelects.nth(2).locator('.rf-custom-select-option', { hasText: 'Un PNG' }).click();
  await page.locator('[data-test=bond-npc]').fill('Mastro Orsolo');
  await page.locator('[data-test=bond-note]').fill('gli deve cento monete');
  await page.locator('[data-test=bond-secret]').check();
  await page.locator('[data-test=bond-save]').click();
  await page.locator('[data-test=bond]').waitFor({ timeout: 15000 });
  const bondText = (await page.locator('[data-test=bond]').first().innerText()).replace(/\s+/g, ' ').trim();
  const bondNodes = await page.locator('[data-test=bond-node]').count();
  if (!/Gilda dei ladri/.test(bondText) || !/Mastro Orsolo/.test(bondText) || !/debito/i.test(bondText) || !/segreto/i.test(bondText) || bondNodes < 2) {
    throw new Error(`bonds: "${bondText}" nodes=${bondNodes}`);
  }
  await shot(page, 'campaign-bonds', 'main');
  ok('bonds: a faction tied to an NPC by name in secret, drawn on the map and listed');
  // The vault of Obsidian notes: a .zip uploaded, a note opened from the folders, its [[link]] followed, the note linking
  // back listed, back to the first note
  await page.locator('[data-test=campaign-tab-vault]').click();
  await page.locator('[data-test=vault-empty]').waitFor({ timeout: 15000 });
  await page.locator('[data-test=vault-upload-zip]').setInputFiles({
    name: 'Vault.zip', mimeType: 'application/zip',
    buffer: storedZip({
      'Vault/Luoghi/Cripta.md': '---\nluogo: Sottosuolo\n---\n# Cripta\n\nIl [[Lich|signore dei morti]] dorme qui. #dungeon\n\n> [!warning] Trappola\n> Il pavimento crolla.',
      'Vault/PNG/Lich.md': 'Un non morto antico.',
      'Vault/.obsidian/app.json': '{}'
    })
  });
  await page.locator('[data-test=vault-folder]').first().waitFor({ timeout: 30000 });
  await page.locator('[data-test=vault-folder]', { hasText: 'Luoghi' }).click();
  await page.locator('[data-test=vault-file]', { hasText: 'Cripta' }).click();
  await page.locator('[data-test=vault-note] .rf-callout').waitFor({ timeout: 15000 });
  const vaultProps = (await page.locator('.rf-vault-props').innerText()).replace(/\s+/g, ' ').trim();
  await page.locator('[data-test=vault-note] a', { hasText: 'signore dei morti' }).click();
  await page.waitForFunction(() => document.querySelector('[data-test=vault-note-title]')?.textContent?.trim() === 'Lich', null, { timeout: 15000 });
  await page.locator('[data-test=vault-backlinks]').waitFor({ timeout: 15000 });
  const vaultBacklinks = await page.locator('[data-test=vault-backlinks] [class~=rf-vault-hit]').count();
  await page.locator('[data-test=vault-back]').click();
  await page.waitForFunction(() => document.querySelector('[data-test=vault-note-title]')?.textContent?.trim() === 'Cripta', null, { timeout: 15000 });
  const vaultFiles = await page.locator('[data-test=vault-file]').count();
  await shot(page, 'campaign-vault', 'main');
  if (vaultProps !== 'luogo Sottosuolo' || vaultBacklinks !== 1 || vaultFiles !== 2) {
    throw new Error(`unexpected vault: ${JSON.stringify({ vaultProps, vaultBacklinks, vaultFiles })}`);
  }
  ok('vault: a .zip of Obsidian notes uploaded (its hidden folder left out), a note with its properties and callout, its [[link]] followed, the note linking back listed, back again');
  // An encounter: three goblins and the party, its difficulty, the fight starts and the turn moves on
  await page.locator('[data-test=campaign-tab-encounters]').click();
  await page.locator('[data-test=encounter-new-name]').fill('Imboscata');
  await page.locator('[data-test=encounter-new-create]').click();
  await page.locator('[data-test=encounter-monster-search]').waitFor({ timeout: 15000 });
  // The generator fills the new encounter with monsters for the party and says what it added; then they go, for the goblins
  await page.locator('[data-test=encounter-generate]').click();
  await page.locator('[data-test=encounter-gen-result]').waitFor({ timeout: 30000 });
  campaignUi.generated = (await page.locator('[data-test=encounter-gen-result]').innerText()).trim();
  campaignUi.generatedFoes = await page.locator('[data-test=encounter-combatant]').count();
  for (let guard = 0; guard < 20 && await page.locator('[data-test=combatant-remove]').count() > 0; guard++) {
    await page.locator('[data-test=combatant-remove]').first().click();
    await page.waitForTimeout(150);
  }
  for (let i = 0; i < 50 && await page.locator('[data-test=encounter-combatant]').count() > 0; i++) await page.waitForTimeout(100);
  if (!/^Aggiunti: /.test(campaignUi.generated) || campaignUi.generatedFoes < 2) throw new Error(`the generator added nothing: ${JSON.stringify(campaignUi)}`);
  await page.locator('[data-test=encounter-monster-search]').fill('goblin');
  const goblinPick = page.locator('.rf-monster-pick').filter({ has: page.locator('.rf-monster-pick-name', { hasText: /^Goblin$/ }) });
  await goblinPick.waitFor({ timeout: 30000 });
  await goblinPick.locator('input').fill('3');
  await goblinPick.locator('[data-test=encounter-monster-add]').click();
  await page.locator('[data-test=encounter-combatant]').nth(2).waitFor({ timeout: 15000 });
  await page.locator('[data-test=encounter-add-party]').click();
  // The names are in inputs (the master can rename them): the party arrives as a fourth combatant
  await page.locator('[data-test=encounter-combatant]').nth(3).waitFor({ timeout: 15000 });
  campaignUi.combatants = await page.locator('[data-test=encounter-combatant]').count();
  const combatantNames = await page.locator('[data-test=combatant-name]').evaluateAll((els) => els.map((e) => e.value));
  campaignUi.goblins = combatantNames.filter((n) => /^Goblin [123]$/.test(n)).length;
  campaignUi.hero = combatantNames.includes('Eroe di prova');
  for (let i = 0; i < 50 && await page.locator('[data-test=combatant-sheet]').count() === 0; i++) await page.waitForTimeout(100);
  campaignUi.sheetLink = await page.locator('[data-test=combatant-sheet]').count();
  campaignUi.rating = (await page.locator('[data-test=encounter-rating]').innerText()).trim();
  await shot(page, 'campaign-encounter', 'main');
  await page.locator('[data-test=encounter-start]').click();
  await page.locator('[data-test=encounter-round]', { hasText: 'Round 1' }).waitFor({ timeout: 15000 });
  for (let i = 0; i < 4; i++) await page.locator('[data-test=encounter-next]').click();
  await page.locator('[data-test=encounter-round]', { hasText: 'Round 2' }).waitFor({ timeout: 15000 });
  campaignUi.current = await page.locator('.rf-combatant.current').count();
  // Sessions: the master plans the next one (date, plan, notes behind the screen); the overview shows it
  await page.locator('[data-test=campaign-tab-sessions]').click();
  // The section stays in the address: a reload opens it again
  await page.waitForURL(/[?&]tab=sessions/, { timeout: 10000 });
  await page.reload();
  await page.locator('[data-test=campaign-tab-sessions].active').waitFor({ timeout: 30000 });
  campaignUi.calendar = await page.locator('[data-test=session-calendar]').getAttribute('href');
  {
    // The scheduler is served with the app as a page of its own (not the Blazor index)
    const scheduler = await page.context().newPage();
    await scheduler.goto(new URL('/scheduler/index.html', page.url()).href);
    campaignUi.scheduler = (await scheduler.locator('.sc-brand .kicker-orange').textContent({ timeout: 15000 }).catch(() => '') || '').trim();
    await scheduler.close();
  }
  await page.locator('[data-test=session-new]').click();
  await page.locator('[data-test=session-title]').fill('La cripta');
  const sessionDay = new Date(Date.now() + 3 * 86400000);
  const pad = (n) => String(n).padStart(2, '0');
  await page.locator('[data-test=session-when]').fill(`${sessionDay.getFullYear()}-${pad(sessionDay.getMonth() + 1)}-${pad(sessionDay.getDate())}T21:00`);
  await page.locator('[data-test=session-plan]').fill('Portate i dadi e la mappa.');
  await page.locator('[data-test=session-master-notes]').fill('Il lich è il sindaco.');
  await page.locator('[data-test=session-save]').click();
  await page.locator('[data-test=session]', { hasText: 'La cripta' }).waitFor({ timeout: 15000 });
  campaignUi.session = (await page.locator('[data-test=session]').first().innerText()).replace(/\s+/g, ' ').trim();
  await shot(page, 'campaign-sessions', 'main');
  // "Nella puntata precedente…": the recap of the first session becomes the narration on top of the next one's plan
  // (the rules write it in automated browsers)
  await page.locator('[data-test=session]', { hasText: 'La cripta' }).locator('[data-test=session-edit]').click();
  await page.locator('[data-test=session-tab-recap]').click();
  await page.locator('[data-test=session-recap]').fill('- Gli eroi scoprono un passaggio segreto sotto l\'altare.\n- Il custode li tradisce e fugge con la chiave.');
  await page.locator('[data-test=session-save]').click();
  await page.locator('[data-test=session-form]').waitFor({ state: 'hidden', timeout: 15000 });
  await page.locator('[data-test=session-new]').click();
  await page.locator('[data-test=previously-write]').click();
  const narration = await page.locator('[data-test=previously-text]').inputValue({ timeout: 15000 });
  await page.locator('[data-test=previously-use]').click();
  const planWithNarration = await page.locator('[data-test=session-plan]').inputValue();
  if (!/passaggio segreto/.test(narration) || !/tradisce/.test(narration) || !planWithNarration.startsWith('## Nella puntata precedente')) {
    throw new Error(`previously: narration="${narration}" plan="${planWithNarration.slice(0, 60)}"`);
  }
  await page.locator('[data-test=session-form] .rf-ses-close').click();
  ok('previously: the recap of a session becomes the narration added on top of the next session\'s plan');
  // The manual of the campaign: a Lorebinder document made by the master opens in Lorebinder, saved on the account
  // (the title written there comes back after a reload)
  await page.locator('[data-test=campaign-tab-lore]').click();
  await page.locator('[data-test=lore-new]').click();
  await page.locator('[data-test=lore-title]').fill('Atlante della cripta');
  await page.locator('[data-test=lore-create]').click();
  await page.waitForURL(/\/lorebinder\/(index\.html)?\?doc=/, { timeout: 30000 });
  await page.locator('[data-test=lore-status][data-state=saved]').waitFor({ timeout: 30000 });
  await page.locator('[data-test=lore-editor] [data-meta=subtitle]').fill('Appunti del master');
  await page.locator('[data-test=lore-editor] [data-action=section-add]').click();
  // A monster block filled from the compendium (the Goblin of the Base content, its statblock copied in the block)
  await page.locator('[data-test=lore-editor] [data-action=block-add][data-type=mostro]').first().click();
  await page.locator('[data-test=lore-comp-open]').first().click();
  await page.locator('[data-test=lore-comp-search]').fill('Goblin');
  await page.locator('[data-test=lore-comp-hit]').filter({ has: page.locator('.docs-title', { hasText: /^Goblin$/ }) }).first().locator('[data-comp-pick]').click();
  await page.locator('[data-test=lore-comp-dialog]').waitFor({ state: 'hidden', timeout: 15000 });
  await page.locator('[data-test=lore-status][data-state=saving]').waitFor({ timeout: 10000 }).catch(() => {});
  await page.locator('[data-test=lore-status][data-state=saved]').waitFor({ timeout: 30000 });
  await shot(page, 'lorebinder', null);
  await page.reload();
  await page.locator('[data-test=lore-status][data-state=saved]').waitFor({ timeout: 30000 });
  const lore = {
    subtitle: await page.locator('[data-test=lore-editor] [data-meta=subtitle]').inputValue(),
    sections: await page.locator('[data-test=lore-editor] .section').count(),
    cover: (await page.locator('[data-test=lore-document] .cover h1').textContent().catch(() => '') || '').trim(),
    monster: await page.locator('[data-test=lore-editor] input[data-k=nome]').first().inputValue().catch(() => ''),
    abilities: await page.locator('[data-test=lore-editor] input[data-k=car]').first().inputValue().catch(() => ''),
  };
  results.push(`INFO Lorebinder: ${JSON.stringify(lore)}`);
  if (lore.subtitle !== 'Appunti del master' || lore.sections !== 1 || lore.cover !== 'Atlante della cripta' || lore.monster !== 'Goblin' || !/^\d+(,\d+){5}$/.test(lore.abilities)) throw new Error(`unexpected Lorebinder document: ${JSON.stringify(lore)}`);
  ok('campaign manual: a Lorebinder document created from the campaign, edited (a monster block filled from the compendium) and saved on the account');
  // The Dice page, free rolls (kept in this browser): with "keep the dice" the same d6 is rolled again and again
  await page.goto(`${base}/dice`);
  await page.locator('[data-test=roll-d6]').click();
  await page.locator('[data-test=roll-keep]').check();
  await page.locator('[data-test=roll-go]').click();
  // On a narrow window the history is a tab of its own: it is opened before the roll is looked for
  const narrowDice = await page.locator('[data-test=dice-tab-log]').isVisible();
  if (narrowDice) await page.locator('[data-test=dice-tab-log]').click();
  await page.locator('[data-test=roll]').first().waitFor({ timeout: 15000 });
  if (narrowDice) await page.locator('[data-test=dice-tab-console]').click();
  await page.locator('[data-test=roll-go]').click();
  await page.waitForFunction(() => document.querySelectorAll('[data-test=roll]').length >= 2, null, { timeout: 15000 });
  const freeDice = {
    expression: await page.locator('[data-test=roll-expression]').inputValue(),
    local: await page.locator('[data-test=rolls-local]').count(),
    rolls: await page.locator('[data-test=roll]').count()
  };
  await page.locator('[data-test=roll-keep]').uncheck();
  await shot(page, 'dice-free', 'main');
  results.push(`INFO free dice: ${JSON.stringify(freeDice)}`);
  if (freeDice.expression !== '1d6' || freeDice.local !== 1 || freeDice.rolls < 2) throw new Error(`unexpected free dice: ${JSON.stringify(freeDice)}`);
  ok('dice page: free rolls kept in the browser; "keep the dice" rolls the same d6 again without picking it');
  // The shared dice table of the campaign, on the Dice page now: a roll of the roller, then one made on the sheet
  await page.goto(`${base}/dice?campaign=${campaignUrl.split('/').pop()}`);
  await page.locator('[data-test=roll-expression]').fill('2d6+3');
  await page.locator('[data-test=roll-label]').fill('Danni della spada');
  await page.locator('[data-test=roll-go]').click();
  await keepSize();
  await page.locator('[data-test=roll]', { hasText: 'Danni della spada' }).waitFor({ timeout: 15000 });
  // The console: a d20 with advantage and a d6 picked one by one, behind the screen; it lands in the dice tray, then the
  // master shows it to the table
  await page.locator('[data-test=roll-reset]').click();
  await page.locator('[data-test=roll-d20]').click();
  await page.locator('[data-test=roll-d6]').click();
  await page.locator('[data-test=roll-advantage]').click();
  campaignUi.formula = await page.locator('[data-test=roll-expression]').inputValue();
  await page.locator('[data-test=roll-hidden]').click();
  await page.locator('[data-test=roll-label]').fill('Trappola');
  await page.locator('[data-test=roll-go]').click();
  campaignUi.tray = await page.locator('[data-test=sheet-last-roll]').waitFor({ timeout: 8000 }).then(() => 1, () => 0);
  const trap = page.locator('[data-test=roll]', { hasText: 'Trappola' });
  await trap.locator('[data-test=roll-reveal]').waitFor({ timeout: 15000 });
  // The popup closes on its own once the dice land, and the console starts over
  await page.locator('[data-test=sheet-last-roll]').waitFor({ state: 'detached', timeout: 8000 });
  campaignUi.afterRoll = `${await page.locator('[data-test=roll-expression]').inputValue()}|${await page.locator('[data-test=roll-modifier]').innerText()}|${await page.locator('.rf-dice-pick-btn.selected').count()}`;
  campaignUi.trapDice = await trap.locator('.rf-dice-chip').count();
  await shot(page, 'campaign-roll-hidden', 'main');
  await trap.locator('[data-test=roll-reveal]').click();
  await page.waitForFunction(() => [...document.querySelectorAll('[data-test=roll]')].some((r) => r.textContent.includes('Trappola') && !r.classList.contains('secret')), null, { timeout: 15000 });
  campaignUi.revealed = await page.locator('[data-test=roll].secret').count();
  await page.goto(sheetUrl);
  await page.locator('[data-test=sheet-initiative]').click();
  campaignUi.sheetShared = await page.locator('[data-test=dice-shared]').count();
  await page.waitForTimeout(1500);
  await openCampaign(page, campaignUrl);
  campaignUi.nextSession = (await page.locator('[data-test=campaign-next-session]').innerText()).replace(/\s+/g, ' ').trim();
  await shot(page, 'campaign-next-session', '[data-test=campaign-next-session]');
  await page.goto(`${base}/dice?campaign=${campaignUrl.split('/').pop()}`);
  await page.locator('[data-test=roll]', { hasText: 'Iniziativa' }).waitFor({ timeout: 15000 });
  campaignUi.rolls = (await page.locator('[data-test=roll] [data-test=roll-label-text]').allInnerTexts()).join(',');
  campaignUi.rollers = (await page.locator('[data-test=roll-roller]').allInnerTexts()).join(',');
  campaignUi.rollerColors = await page.locator('[data-test=roll-roller]').evaluateAll((els) => els.map((e) => getComputedStyle(e).color).join('|'));
  await shot(page, 'campaign-rolls', 'main');
  await page.setViewportSize({ width: 390, height: 844 });
  await page.waitForTimeout(300);
  await shot(page, 'phone-campaign-rolls', 'main');
  await page.setViewportSize({ width: 1280, height: 900 });
  // Images: uploaded from the goblin's card in the compendium and chosen as its picture (the goblin's tokens show it);
  // there is no images page of its own
  const art = await page.screenshot({ clip: { x: 0, y: 0, width: 320, height: 320 } });
  await page.goto(`${base}/monsters`);
  await page.locator('[data-test=monster-group]').first().waitFor({ timeout: 60000 });
  await page.locator('[data-test=monster-search]').fill('goblin');
  await page.locator('[data-test=monster-card]').filter({ has: page.locator('.rf-card-title', { hasText: /^Goblin$/ }) }).click();
  await page.locator('[data-test=monster-picture-pick]').click();
  await page.locator('[data-test=image-upload] input[type=file]').setInputFiles({ name: 'goblin.png', mimeType: 'image/png', buffer: art });
  await page.locator('[data-test=monster-picture] img').waitFor({ timeout: 15000 });
  const imagesUi = {
    loaded: await page.locator('[data-test=monster-picture] img').evaluate((img) => img.complete && img.naturalWidth > 0),
    nav: await page.locator('[data-test=nav-images]').count()
  };
  await shot(page, 'images', '[data-test=monster-detail]');
  results.push(`INFO images: ${JSON.stringify(imagesUi)}`);
  if (!imagesUi.loaded || imagesUi.nav !== 0) throw new Error(`unexpected images: ${JSON.stringify(imagesUi)}`);
  ok('images: a picture uploaded from the goblin\'s card and chosen as its portrait; no images page in the menu');
  await openCampaign(page, campaignUrl);
  // The virtual tabletop: a map from a picture, the character and a goblin on it, the character dragged two cells right,
  // the map shown to the players
  await page.locator('[data-test=campaign-tab-map]').click();
  await page.locator('[data-test=map-empty]').waitFor({ timeout: 15000 });
  await page.locator('[data-test=map-new]').click();
  const mapPng = await page.evaluate(() => {
    const canvas = document.createElement('canvas');
    canvas.width = 700;
    canvas.height = 490;
    const ctx = canvas.getContext('2d');
    ctx.fillStyle = '#2f4f3a';
    ctx.fillRect(0, 0, 700, 490);
    // The picture's own grid of 70 px squares: the overlay must sit on it exactly
    ctx.strokeStyle = '#9fbf8f';
    ctx.lineWidth = 2;
    for (let x = 0; x <= 700; x += 70) { ctx.beginPath(); ctx.moveTo(x, 0); ctx.lineTo(x, 490); ctx.stroke(); }
    for (let y = 0; y <= 490; y += 70) { ctx.beginPath(); ctx.moveTo(0, y); ctx.lineTo(700, y); ctx.stroke(); }
    return canvas.toDataURL('image/png').split(',')[1];
  });
  await page.locator('[data-test=map-new-image] input[type=file]').setInputFiles({ name: 'cripta.png', mimeType: 'image/png', buffer: Buffer.from(mapPng, 'base64') });
  await page.locator('[data-test=map-new-dialog] img').waitFor({ timeout: 15000 });
  await page.locator('[data-test=map-new-save]').click();
  await page.locator('[data-test=map-stage]').waitFor({ timeout: 15000 });
  // The editor: walls painted with a box over the third row of cells, a difficult cell with the brush, the zones counted
  await page.locator('[data-test=map-brush-wall]').click();
  await page.locator('[data-test=map-shape-box]').click();
  const stageGrid = await page.locator('svg[data-test=map-grid]').boundingBox();
  // Points of the picture (700 × 490) on the screen, whatever the zoom
  const at = (x, y) => [stageGrid.x + x * stageGrid.width / 700, stageGrid.y + y * stageGrid.height / 490];
  await page.mouse.move(...at(75, 145));
  await page.mouse.down();
  await page.mouse.move(...at(140, 175), { steps: 3 });
  await page.mouse.move(...at(200, 205), { steps: 3 });
  await page.mouse.up();
  await shot(page, 'map-editor-walls', 'body');
  await page.locator('[data-test=map-terrain-cell][data-kind=Wall]').nth(1).waitFor({ timeout: 15000 });
  await page.locator('[data-test=map-brush-difficult]').click();
  await page.locator('[data-test=map-shape-cell]').click();
  await page.mouse.click(...at(455, 315));
  await page.locator('[data-test=map-terrain-cell][data-kind=Difficult]').waitFor({ timeout: 15000 });
  // The counter follows the save of the brush: wait for it rather than read it in the same frame
  await page.waitForFunction(() => /Difficili: 1/.test(document.querySelector('[data-test=map-zone-counts]')?.textContent ?? ''), null, { timeout: 15000 }).catch(() => {});
  const zoneUi = {
    walls: await page.locator('[data-test=map-terrain-cell][data-kind=Wall]').count(),
    difficult: await page.locator('[data-test=map-terrain-cell][data-kind=Difficult]').count(),
    counts: (await page.locator('[data-test=map-zone-counts]').innerText()).replace(/\s+/g, ' ').trim()
  };
  await shot(page, 'map-editor-zones', 'main');
  await page.locator('[data-test=map-preview-players]').click();
  zoneUi.hiddenInPreview = await page.locator('[data-test=map-terrain]').count();
  await page.locator('[data-test=map-preview-editor]').click();
  await page.locator('[data-test=map-clear-terrain]').click();
  await page.locator('[data-test=map-terrain]').waitFor({ state: 'detached', timeout: 15000 });
  await page.locator('[data-test=map-brush-select]').click();
  results.push(`INFO map editor: ${JSON.stringify(zoneUi)}`);
  if (zoneUi.walls !== 2 || zoneUi.difficult !== 1 || !/Muri: 2 · Difficili: 1/.test(zoneUi.counts) || zoneUi.hiddenInPreview !== 0) throw new Error(`unexpected map zones: ${JSON.stringify(zoneUi)}`);
  ok('map editor: walls painted with a box, a difficult cell with the brush, the zones counted and hidden in the players\' view, then cleared');
  await page.locator('[data-test=map-tab-tokens]').click();
  await page.locator('[data-test=map-add-character]').first().click();
  await page.locator('[data-test=map-token]').first().waitFor({ timeout: 15000 });
  await page.locator('[data-test=map-monster-search]').fill('goblin');
  await page.locator('[data-test=map-monster-result]', { hasText: /^Goblin\b/ }).first().click();
  await page.locator('[data-test=map-token][data-label=Goblin]').waitFor({ timeout: 15000 });
  const hero = page.locator('[data-test=map-token]').first();
  // Adding tokens from the panel may scroll the page: the drag needs the map in view
  await page.evaluate(() => window.scrollTo(0, 0));
  await hero.scrollIntoViewIfNeeded();
  await page.waitForTimeout(300);
  const box = await hero.boundingBox();
  await page.mouse.move(box.x + box.width / 2, box.y + box.height / 2);
  await page.mouse.down();
  await page.waitForTimeout(300);
  await page.mouse.move(box.x + box.width / 2 + 70, box.y + box.height / 2, { steps: 5 });
  await page.mouse.move(box.x + box.width / 2 + 140, box.y + box.height / 2, { steps: 5 });
  await page.mouse.up();
  await page.waitForTimeout(800);
  // Hovering the goblin shows its name and numbers; clicking it opens its card
  const goblin = page.locator('[data-test=map-token][data-label=Goblin]');
  await goblin.hover();
  await page.waitForTimeout(200);
  const goblinTip = (await goblin.locator('[data-test=map-token-tip]').innerText()).replace(/\s+/g, ' ').trim();
  const tipVisible = await goblin.locator('[data-test=map-token-tip]').isVisible();
  await goblin.click();
  await page.locator('[data-test=map-token-card]').waitFor({ timeout: 15000 });
  const goblinCard = (await page.locator('[data-test=map-token-card-stats]').innerText()).replace(/\s+/g, ' ').trim();
  // The arrows move the token whose toolbar is open, one cell at a time
  const goblinTop = async () => goblin.evaluate((el) => el.style.top);
  const keyMoves = [await goblinTop()];
  await page.keyboard.press('ArrowDown');
  await page.waitForTimeout(600);
  keyMoves.push(await goblinTop());
  await page.keyboard.press('ArrowUp');
  await page.waitForTimeout(600);
  keyMoves.push(await goblinTop());
  const goblinTabs = await page.locator('[data-test=map-token-card] .rf-hud-dock-item').count();
  await shot(page, 'campaign-map-card', '[data-test=map-stage]');
  await page.locator('.rf-vtt-card-close').click();
  await page.locator('[data-test=map-tab-grid]').click();
  // The cells of the overlay are squares (70 × 70 on the picture), then hexagons
  const cellBox = await page.locator('[data-test=map-grid] pattern').evaluate((p) => `${p.getAttribute('width')}x${p.getAttribute('height')}`);
  await page.locator('[data-test=map-grid-type] .rf-custom-select-trigger').click();
  await page.locator('[data-test=map-grid-type] .rf-custom-select-option', { hasText: 'righe' }).click();
  await page.waitForTimeout(300);
  const hexBox = await page.locator('[data-test=map-grid] pattern').evaluate((p) => `${p.getAttribute('width')}x${p.getAttribute('height')}`);
  await shot(page, 'campaign-map-hex', '[data-test=map-stage]');
  await page.locator('[data-test=map-grid-type] .rf-custom-select-trigger').click();
  await page.locator('[data-test=map-grid-type] .rf-custom-select-option', { hasText: 'Quadrati' }).click();
  // Aligning the grid: a box over two cells of the picture gives 140 px cells, a box over one gives 70 px back
  const calibrate = async (x1, y1, x2, y2) => {
    await page.locator('[data-test=map-calibrate]').click();
    await page.locator('[data-test=map-calibrate-hint]').waitFor({ timeout: 15000 });
    await page.evaluate(() => window.scrollTo(0, 0));
    await page.waitForTimeout(200);
    const o = await page.locator('svg[data-test=map-grid]').boundingBox();
    await page.mouse.move(o.x + x1, o.y + y1);
    await page.mouse.down();
    await page.mouse.move(o.x + (x1 + x2) / 2, o.y + (y1 + y2) / 2, { steps: 3 });
    await page.mouse.move(o.x + x2, o.y + y2, { steps: 3 });
    await page.mouse.up();
    await page.waitForTimeout(300);
    return page.locator('[data-test=map-grid] pattern').evaluate((p) => `${p.getAttribute('width')}|${p.getAttribute('x')}|${p.getAttribute('y')}`);
  };
  const calibrated = [await calibrate(140, 210, 280, 350), await calibrate(210, 140, 280, 210)];
  await page.locator('[data-test=map-shown]').check();
  await page.locator('[data-test=map-save]').click();
  await page.waitForTimeout(1000);
  const mapUi = {
    name: await page.locator('[data-test=map-name]').inputValue(),
    tokens: await page.locator('[data-test=map-token]').count(),
    heroLeft: await hero.evaluate((el) => el.style.left),
    shown: await page.locator('[data-test=map-shown]').isChecked(),
    goblinTip, tipVisible, goblinCard, cellBox, hexBox, calibrated, keyMoves: keyMoves.join(','), goblinTabs,
    names: await page.locator('[data-test=map-token-name]').count(),
    goblinArt: await goblin.locator('.rf-vtt-token-face img').count()
  };
  await shot(page, 'campaign-map', 'main');
  results.push(`INFO map: ${JSON.stringify(mapUi)}`);
  if (mapUi.name !== 'cripta' || mapUi.tokens !== 2 || mapUi.heroLeft !== '140px' || !mapUi.shown || !/^Goblin Mostro · PF 7\/7 · CA \d+ · GS/.test(mapUi.goblinTip)
    || mapUi.goblinTip.match(/CA \d+/)?.[0] !== mapUi.goblinCard.match(/CA \d+/)?.[0]
    || !mapUi.tipVisible || !/CA \d+/.test(mapUi.goblinCard) || mapUi.cellBox !== '70x70' || mapUi.hexBox !== '70x121.24'
    || mapUi.calibrated.join(',') !== '140|0|70,70|0|0' || mapUi.keyMoves !== '0px,70px,0px' || mapUi.goblinTabs !== 6 || mapUi.names !== 2 || mapUi.goblinArt !== 1
    || !/^7\/7 · CA \d+ · GS/.test(mapUi.goblinCard)) throw new Error(`unexpected map: ${JSON.stringify(mapUi)}`);
  // A copy of the map with its tokens, then deleted
  await page.locator('[data-test=map-duplicate]').click();
  await page.locator('[data-test=map-select]', { hasText: 'cripta (copia)' }).waitFor({ timeout: 15000 });
  mapUi.copyTokens = await page.locator('[data-test=map-token]').count();
  mapUi.copyShown = await page.locator('[data-test=map-shown]').isChecked();
  await page.locator('[data-test=map-delete]').click();
  await page.locator('[data-test=map-delete-yes]').click();
  await page.locator('[data-test=map-select]', { hasText: 'cripta' }).waitFor({ timeout: 15000 });
  await page.waitForTimeout(500);
  results.push(`INFO map copy: ${mapUi.copyTokens} tokens, shown=${mapUi.copyShown}, back on ${await page.locator('[data-test=map-name]').inputValue()}`);
  if (mapUi.copyTokens !== 2 || mapUi.copyShown || await page.locator('[data-test=map-name]').inputValue() !== 'cripta') throw new Error('unexpected map copy');
  ok('virtual tabletop prep: a map from a picture with its square grid lined up, the character and a goblin as tokens, the character dragged two cells, the goblin\'s numbers on hover and its card on click, a hex grid, the grid aligned on a box drawn over the picture, the map shown to the players and duplicated');
  // The table on the whole window: the map shown, the tools on the left, the ruler three cells long
  const campaignPath = new URL(page.url()).pathname;
  await page.locator('[data-test=map-open-vtt]').click();
  await page.locator('[data-test=vtt] [data-test=map-token]').first().waitFor({ timeout: 30000 });
  const vttPath = new URL(page.url()).pathname;
  // The signed-in pages on a phone (375 px): each one photographed and checked for content wider than the screen
  {
    const phone = await browser.newContext({ storageState: await context.storageState(), viewport: { width: 375, height: 812 }, isMobile: true, hasTouch: true });
    const mobile = await phone.newPage();
    const tour = async (path, name, ready = 'main') => {
      await mobile.goto(`${base}${path}`);
      await mobile.locator(ready).first().waitFor({ timeout: 60000 }).catch(() => {});
      await mobile.waitForTimeout(800);
      await shot(mobile, `phone-${name}`, null);
      const wide = await overflowOf(mobile, path);
      if (wide) phoneWide.push(wide);
    };
    for (const [path, name] of [['/characters', 'characters'], ['/campaigns', 'campaigns'], ['/monsters', 'monsters'], ['/magic-items', 'magic-items'],
      ['/npcs', 'npcs'], ['/modules', 'modules'], ['/search', 'search'], ['/trash', 'trash']]) {
      await tour(path, name);
    }
    await tour(campaignPath, 'campaign', '[data-test=campaign-tabs]');
    const tabs = mobile.locator('[data-test=campaign-tabs] button, [data-test=campaign-tabs] a');
    for (let i = 0; i < await tabs.count(); i++) {
      await tabs.nth(i).click().catch(() => {});
      await mobile.waitForTimeout(700);
      await shot(mobile, `phone-campaign-tab-${i}`, null);
      const wide = await overflowOf(mobile, `${campaignPath} tab ${i}`);
      if (wide) phoneWide.push(wide);
    }
    // The table upright works too: the tools on a rail over the map, the phone's bar along the bottom (panels,
    // initiative, dice, log), the card of a token as a sheet, the panels behind one button, the controls of the table
    // behind its status; sideways the same with a dock in the corner. Nothing off the screen
    await mobile.goto(`${base}${vttPath}`);
    await mobile.locator('[data-test=vtt] [data-test=map-token]').first().waitFor({ timeout: 60000 });
    await mobile.waitForTimeout(1500);
    await shot(mobile, 'phone-vtt-upright', null);
    const uprightWide = await overflowOf(mobile, `${vttPath} upright`);
    if (uprightWide) phoneWide.push(uprightWide);
    await mobile.locator('[data-test=vtt] [data-test=map-token]').first().click().catch(() => {});
    await mobile.waitForTimeout(1200);
    const uprightSheet = await mobile.locator('[data-test=vtt-phone-sheet] [data-test=map-token-card]').count();
    await shot(mobile, 'phone-vtt-upright-token', null);
    await mobile.keyboard.press('Escape').catch(() => {});
    const phoneUi = { nav: await mobile.locator('[data-test=vtt-mnav]').count(), railPanels: await mobile.locator('[data-test=vtt-tool-tokens]').isVisible() };
    await mobile.locator('[data-test=vtt-mnav-panels]').click();
    await mobile.locator('[data-test=vtt-mhub]').waitFor({ timeout: 10000 });
    phoneUi.tiles = await mobile.locator('[data-test=vtt-mhub-tile]').count();
    await shot(mobile, 'phone-vtt-upright-panels', null);
    await mobile.locator('[data-test=vtt-mhub-tile][data-tool=tokens]').click();
    await mobile.waitForTimeout(1000);
    phoneUi.tokens = await mobile.locator('[data-test=vtt-tab-tool][data-tool=tokens]').count();
    await shot(mobile, 'phone-vtt-upright-tokens', null);
    const uprightPanelWide = await overflowOf(mobile, `${vttPath} upright tokens`);
    if (uprightPanelWide) phoneWide.push(uprightPanelWide);
    await mobile.locator('[data-test=vtt-drawer-close]').click();
    await mobile.locator('[data-test=vtt-mnav-dice]').click();
    await mobile.waitForTimeout(800);
    phoneUi.dice = await mobile.locator('[data-test=vtt-drawer] [data-test=vtt-tab-dice]').count();
    phoneUi.floating = await mobile.locator('[data-test=vtt-dice-card]').count();
    await shot(mobile, 'phone-vtt-upright-dice', null);
    await mobile.locator('[data-test=vtt-drawer-close]').click();
    await mobile.locator('[data-test=vtt-mstatus]').click();
    await mobile.locator('[data-test=vtt-mtable]').waitFor({ timeout: 10000 });
    phoneUi.table = await mobile.locator('[data-test=vtt-mtable] [data-test=vtt-connection]').count();
    await shot(mobile, 'phone-vtt-upright-table', null);
    await mobile.locator('[data-test=vtt-drawer-close]').click();
    results.push(`INFO phone table bar: ${JSON.stringify(phoneUi)}`);
    if (phoneUi.nav !== 1 || phoneUi.railPanels || phoneUi.tiles !== 8 || phoneUi.tokens !== 1 || phoneUi.dice !== 1 || phoneUi.floating !== 0 || phoneUi.table !== 1) throw new Error(`unexpected phone table bar: ${JSON.stringify(phoneUi)}`);
    await mobile.setViewportSize({ width: 812, height: 375 });
    await mobile.waitForTimeout(1500);
    await shot(mobile, 'phone-vtt-landscape', null);
    const vttWide = await overflowOf(mobile, `${vttPath} sideways`);
    if (vttWide) phoneWide.push(vttWide);
    // The card may still be open from upright: a click on its token would close it
    if (await mobile.locator('[data-test=vtt-phone-sheet] [data-test=map-token-card]').count() === 0) {
      await mobile.locator('[data-test=vtt] [data-test=map-token]').first().click().catch(() => {});
    }
    await mobile.waitForTimeout(1200);
    const sheet = await mobile.locator('[data-test=vtt-phone-sheet] [data-test=map-token-card]').count();
    await shot(mobile, 'phone-vtt-token', null);
    const sheetWide = await overflowOf(mobile, `${vttPath} token card`);
    if (sheetWide) phoneWide.push(sheetWide);
    await mobile.keyboard.press('Escape').catch(() => {});
    for (const tool of ['fog', 'light']) {
      await mobile.locator(`[data-test=vtt-tool-${tool}]`).click().catch(() => {});
      await mobile.waitForTimeout(1000);
      await shot(mobile, `phone-vtt-${tool}`, null);
      const wide = await overflowOf(mobile, `${vttPath} ${tool}`);
      if (wide) phoneWide.push(wide);
      await mobile.locator(`[data-test=vtt-tool-${tool}]`).click().catch(() => {});
    }
    results.push(`INFO phone table: token card as a sheet upright=${uprightSheet}, sideways=${sheet}`);
    if (uprightSheet !== 1 || sheet !== 1) throw new Error(`unexpected table on a phone: upright sheet=${uprightSheet} sideways sheet=${sheet}`);
    await phone.close();
    results.push(`INFO phone (signed in): ${phoneWide.length ? phoneWide.join(' | ') : 'every page fits 375 px'}`);
    if (phoneWide.length) throw new Error(`content wider than a phone: ${phoneWide.join(' | ').slice(0, 300)}`);
    ok('phone (signed in): characters, campaigns (every tab), monsters, magic items, NPCs, modules, search, bin and the table upright and sideways fit the screen, the card of a token as a sheet');
  }
  await page.waitForTimeout(600);
  const tableHero = page.locator('[data-test=vtt] [data-test=map-token]:not([data-label=Goblin])').first();
  const hb = await tableHero.boundingBox();
  await page.locator('[data-test=vtt-tool-ruler]').click();
  await page.mouse.move(hb.x + hb.width / 2, hb.y + hb.height / 2);
  await page.mouse.down();
  await page.mouse.move(hb.x + hb.width / 2 + hb.width * 1.5, hb.y + hb.height / 2 + 2, { steps: 4 });
  await page.mouse.move(hb.x + hb.width / 2 + hb.width * 3, hb.y + hb.height / 2 + 2, { steps: 4 });
  await page.mouse.up();
  const vttUi = {
    ruler: (await page.locator('[data-test=map-ruler-label]').textContent())?.trim(),
    displayed: await page.locator('[data-test=vtt-displayed]').count(),
    zoom: (await page.locator('[data-test=vtt] [data-test=map-zoom]').innerText()).trim(),
    tools: await page.locator('.rf-vtt-tool').count(),
    connection: await page.locator('[data-test=vtt-connection]').getAttribute('data-state')
  };
  await page.locator('[data-test=vtt-tool-tokens]').click();
  await page.locator('[data-test=vtt-drawer]').waitFor({ timeout: 15000 });
  await shot(page, 'vtt-table', null);
  // The tools open side by side as tabs: a second one does not replace the first, a folded panel opens again on the
  // tool asked, and each tab is named after its tool
  await page.locator('[data-test=vtt-tool-handouts]').click();
  await page.locator('[data-test=vtt-tab-tool][data-tool=handouts].active').waitFor({ timeout: 10000 });
  await page.locator('[data-test=vtt-drawer-fold]').click();
  await page.locator('.rf-vtt-drawer.folded').waitFor({ timeout: 10000 });
  await page.locator('[data-test=vtt-tool-sounds]').click();
  await page.locator('[data-test=vtt-tab-tool][data-tool=sounds].active').waitFor({ timeout: 10000 });
  const drawerUi = {
    tabs: await page.locator('[data-test=vtt-tab-tool]').evaluateAll((els) => els.map((e) => e.dataset.tool)),
    folded: await page.locator('.rf-vtt-drawer.folded').count()
  };
  await shot(page, 'vtt-drawer-tabs', '[data-test=vtt-drawer]');
  await page.locator('[data-test=vtt-tab-tool][data-tool=sounds] [data-test=vtt-tab-tool-close]').click();
  drawerUi.afterClose = await page.locator('[data-test=vtt-tab-tool].active').getAttribute('data-tool');
  await page.locator('[data-test=vtt-tool-tokens]').click();
  await page.locator('[data-test=vtt-tool-tokens]').click();
  drawerUi.left = await page.locator('[data-test=vtt-tab-tool]').evaluateAll((els) => els.map((e) => e.dataset.tool));
  await page.locator('[data-test=vtt-drawer-close]').click();
  results.push(`INFO vtt drawer tabs: ${JSON.stringify(drawerUi)}`);
  if (JSON.stringify(drawerUi.tabs) !== '["tokens","handouts","sounds"]' || drawerUi.folded !== 0 || drawerUi.afterClose !== 'handouts' || JSON.stringify(drawerUi.left) !== '["handouts"]') throw new Error(`unexpected drawer tabs: ${JSON.stringify(drawerUi)}`);
  ok('virtual tabletop: the tools open side by side as named tabs, a folded panel opens again on the tool asked, a closed tab leaves the others');
  await page.setViewportSize({ width: 390, height: 844 });
  await page.waitForTimeout(800);
  vttUi.phoneZoom = (await page.locator('[data-test=vtt] [data-test=map-zoom]').innerText()).trim();
  await shot(page, 'phone-vtt-table', null);
  await page.setViewportSize({ width: 1280, height: 900 });
  results.push(`INFO vtt: ${JSON.stringify(vttUi)}`);
  if (vttUi.ruler !== '3 · 4,5 m' || vttUi.displayed !== 1 || vttUi.zoom === '100%' || vttUi.tools !== 22 || vttUi.connection !== 'live' || vttUi.phoneZoom === vttUi.zoom) throw new Error(`unexpected virtual tabletop: ${JSON.stringify(vttUi)}`);
  ok('virtual tabletop: the table on the whole window with the map shown to the players, fitted to the screen, the tools on the left, the ruler measuring three cells (4,5 m), the map fitted again on a phone');
  // A sphere of 1 cell (1,5 m) around the hero: its cell and the three around it on the map; a stroke, then erased;
  // a note for the masters
  await page.waitForTimeout(800);
  const hb2 = await tableHero.boundingBox();
  const cellPx = hb2.width;
  const hx = hb2.x + hb2.width / 2, hy = hb2.y + hb2.height / 2;
  await page.locator('[data-test=vtt-tool-area]').click();
  await page.locator('[data-test=vtt-area-sphere]').click();
  await page.mouse.move(hx, hy);
  await page.mouse.down();
  await page.mouse.move(hx + cellPx * 0.5, hy + cellPx * 0.6, { steps: 3 });
  await page.mouse.move(hx, hy + cellPx * 1.1, { steps: 3 });
  await page.mouse.up();
  await page.locator('[data-test=map-shape][data-kind=sphere]').waitFor({ state: 'attached', timeout: 15000 });
  await page.locator('[data-test=vtt-tool-draw]').click();
  await page.mouse.move(hx - cellPx, hy + cellPx * 4);
  await page.mouse.down();
  await page.mouse.move(hx, hy + cellPx * 4, { steps: 5 });
  await page.mouse.move(hx + cellPx * 2, hy + cellPx * 4, { steps: 5 });
  await page.mouse.up();
  await page.locator('[data-test=map-shape][data-kind=freehand]').waitFor({ state: 'attached', timeout: 15000 });
  await page.locator('[data-test=vtt-tool-text]').click();
  await page.mouse.click(hx + cellPx * 3, hy + cellPx * 2.5);
  await page.locator('[data-test=vtt-text-input]').fill('Porta segreta');
  await page.locator('[data-test=vtt-text-add]').click();
  await page.locator('[data-test=map-shape][data-kind=note]').waitFor({ state: 'attached', timeout: 15000 });
  // A text for the whole table, then dragged two cells to the right with the selection
  await page.mouse.click(hx + cellPx * 3, hy + cellPx * 5.5);
  await page.locator('[data-test=vtt-text-input]').fill('Ingresso');
  await page.locator('[data-test=vtt-text-shared]').check();
  await page.locator('[data-test=vtt-text-add]').click();
  const sharedText = page.locator('[data-test=map-shape][data-kind=text]');
  await sharedText.waitFor({ state: 'attached', timeout: 15000 });
  const textX = await sharedText.getAttribute('x');
  await page.locator('[data-test=vtt-tool-select]').click();
  const tb = await sharedText.boundingBox();
  await page.mouse.move(tb.x + tb.width / 2, tb.y + tb.height / 2);
  await page.mouse.down();
  await page.mouse.move(tb.x + tb.width / 2 + cellPx, tb.y + tb.height / 2, { steps: 4 });
  await page.mouse.move(tb.x + tb.width / 2 + cellPx * 2, tb.y + tb.height / 2, { steps: 4 });
  await page.mouse.up();
  await page.waitForFunction((old) => document.querySelector('[data-test=map-shape][data-kind=text]')?.getAttribute('x') !== old, textX, { timeout: 15000 });
  const drawUi = {
    sphereCells: await page.locator('[data-test=map-shape][data-kind=sphere] [data-test=map-area-cell]').count(),
    note: (await page.locator('[data-test=map-shape][data-kind=note]').textContent()).trim(),
    textMoved: Math.round(parseFloat(await sharedText.getAttribute('x')) - parseFloat(textX))
  };
  await shot(page, 'vtt-drawings', null);
  await page.locator('[data-test=vtt-tool-erase]').click();
  await page.mouse.click(hx, hy + cellPx * 4);
  await page.locator('[data-test=map-shape][data-kind=freehand]').waitFor({ state: 'detached', timeout: 15000 });
  // By area: a box dragged over the master's note takes it away
  await page.locator('[data-test=vtt-erase-area]').click();
  const nb = await page.locator('[data-test=map-shape][data-kind=note]').boundingBox();
  await page.mouse.move(nb.x - 8, nb.y - 8);
  await page.mouse.down();
  await page.mouse.move(nb.x + nb.width / 2, nb.y + nb.height / 2, { steps: 3 });
  drawUi.eraseBox = await page.locator('[data-test=map-erase-box]').count();
  await page.mouse.move(nb.x + nb.width + 8, nb.y + nb.height + 8, { steps: 3 });
  await page.mouse.up();
  await page.locator('[data-test=map-shape][data-kind=note]').waitFor({ state: 'detached', timeout: 15000 });
  await page.locator('[data-test=vtt-erase-click]').click();
  await page.locator('[data-test=vtt-clear-shapes]').click();
  await page.locator('[data-test=map-shape][data-kind=sphere]').waitFor({ state: 'detached', timeout: 15000 });
  drawUi.left = (await page.locator('[data-test=map-shape]').evaluateAll((els) => els.map((e) => e.dataset.kind))).join(',');
  results.push(`INFO vtt drawings: ${JSON.stringify(drawUi)}`);
  if (drawUi.sphereCells !== 4 || drawUi.note !== '✎ Porta segreta' || drawUi.textMoved < 100 || drawUi.eraseBox !== 1 || drawUi.left !== '') throw new Error(`unexpected drawings: ${JSON.stringify(drawUi)}`);
  ok('virtual tabletop drawings: a sphere of 1,5 m lighting up the hero\'s cell and the three around it, a stroke erased with a click, a text only for the master (marked ✎) erased with a box, a text for the table dragged two cells, all removed with the button');
  // Fog of war: on, a box revealed around the hero; a ping with Alt+click; the players' view brought here
  await page.locator('[data-test=vtt-tool-fog]').click();
  await page.locator('[data-test=vtt-fog-enabled]').check();
  await page.locator('[data-test=map-fog]').waitFor({ timeout: 15000 });
  await page.mouse.move(hx - cellPx * 1.5, hy - cellPx * 0.4);
  await page.mouse.down();
  await page.mouse.move(hx, hy + cellPx, { steps: 3 });
  await page.mouse.move(hx + cellPx * 1.5, hy + cellPx * 1.5, { steps: 3 });
  await page.mouse.up();
  await page.waitForTimeout(500);
  const fogUi = { revealed: await page.locator('[data-test=map-fog] mask rect').count() };
  // The brush covers whole cells: 3×3 around the pointer, along a stroke of two cells; no circles
  await page.locator('[data-test=vtt-fog-cover]').click();
  await page.locator('[data-test=vtt-fog-brush]').click();
  await page.locator('[data-test=vtt-fog-size-2]').click();
  fogUi.sizes = (await page.locator('[data-test=vtt-fog-sizes] button').allInnerTexts()).map((t) => t.trim()).join(',');
  await page.mouse.move(hx - cellPx, hy);
  await page.mouse.down();
  await page.mouse.move(hx + cellPx, hy, { steps: 6 });
  fogUi.preview = await page.locator('[data-ruler] path').count();
  await page.mouse.up();
  await page.waitForTimeout(500);
  fogUi.brushRects = await page.locator('[data-test=map-fog] mask rect').count() - fogUi.revealed;
  fogUi.circles = await page.locator('[data-test=map-fog] mask circle').count();
  await shot(page, 'vtt-fog-brush', null);
  await page.locator('[data-test=vtt-tool-select]').click();
  await page.keyboard.down('Alt');
  await page.mouse.click(hx + cellPx * 3, hy + cellPx * 3);
  await page.keyboard.up('Alt');
  fogUi.ping = await page.locator('[data-test=map-ping]').count();
  await shot(page, 'vtt-fog', null);
  // The ping tool, then the players' areas and pings stopped and allowed again
  await page.waitForTimeout(3200);
  await page.locator('[data-test=vtt-tool-ping]').click();
  // On the hero: the bar of the ping tool covers the bottom of the map
  await page.mouse.click(hx, hy);
  fogUi.pingTool = await page.locator('[data-test=map-ping]').waitFor({ state: 'attached', timeout: 3000 }).then(() => 1, () => 0);
  // A typed ping: "danger" picked in the tool's bar, then the radial menu (Alt+Shift+click) with "point of interest"
  await page.waitForTimeout(3200);
  await page.locator('[data-test=vtt-ping-kind-danger]').click();
  await page.mouse.click(hx, hy);
  fogUi.pingDanger = await page.locator('[data-test=map-ping][data-kind=Danger]').waitFor({ state: 'attached', timeout: 3000 }).then(() => 1, () => 0);
  await page.waitForTimeout(3200);
  await page.locator('[data-test=vtt-tool-select]').click();
  await page.keyboard.down('Alt');
  await page.keyboard.down('Shift');
  await page.mouse.click(hx, hy);
  await page.keyboard.up('Shift');
  await page.keyboard.up('Alt');
  await page.locator('[data-test=vtt-ping-pick-interest]').click();
  fogUi.pingMenu = await page.locator('[data-test=map-ping][data-kind=Interest]').waitFor({ state: 'attached', timeout: 3000 }).then(() => 1, () => 0);
  await page.locator('[data-test=vtt-tool-select]').click();
  await page.locator('[data-test=vtt-lock-players]').click();
  await page.waitForFunction(() => document.querySelector('[data-test=vtt-lock-players]')?.getAttribute('aria-pressed') === 'true', null, { timeout: 15000 }).catch(() => {});
  fogUi.locked = await page.locator('[data-test=vtt-lock-players]').getAttribute('aria-pressed');
  await page.locator('[data-test=vtt-lock-players]').click();
  await page.locator('[data-test=vtt-focus]').click();
  await page.waitForTimeout(500);
  fogUi.message = await page.locator('[data-test=map-message]').count();
  await page.locator('[data-test=vtt-tool-fog]').click();
  await page.locator('[data-test=vtt-fog-enabled]').uncheck();
  await page.locator('[data-test=map-fog]').waitFor({ state: 'detached', timeout: 15000 });
  results.push(`INFO vtt fog: ${JSON.stringify(fogUi)}`);
  if (fogUi.revealed !== 2 || fogUi.sizes !== '1×1,3×3,5×5,7×7' || fogUi.preview !== 1 || fogUi.brushRects < 1 || fogUi.circles !== 0
    || fogUi.ping !== 1 || fogUi.pingTool !== 1 || fogUi.pingDanger !== 1 || fogUi.pingMenu !== 1 || fogUi.locked !== 'true' || fogUi.message !== 0) throw new Error(`unexpected fog: ${JSON.stringify(fogUi)}`);
  ok('virtual tabletop fog of war: turned on over the whole map, a box revealed around the hero, the brush covering whole cells (3×3) along a stroke, a ping with Alt+click and with its tool, the players\' areas and pings stopped and allowed again, the players\' view brought to the master\'s, fog turned off');
  // The fight on the map: the encounter with three goblins starts here (their tokens placed, the hero's reused), the
  // turn goes on, a goblin is knocked prone and hurt, it rolls its initiative from its card; the hero's move shows
  // the metres against its speed
  await page.locator('[data-test=vtt-tool-select]').click();
  await page.locator('[data-test=vtt-pick-encounter]').click();
  await page.locator('[data-test=vtt-start-combat]').click();
  // Already under way in the tracker (round 2): it goes on, without the initiative phase
  await page.locator('[data-test=vtt-init-fight]').waitFor({ timeout: 15000 });
  await page.waitForTimeout(800);
  const combatUi = {
    combatants: await page.locator('[data-test=vtt-combatant]').count(),
    tokens: await page.locator('[data-test=vtt] [data-test=map-token]').count(),
    current: await page.locator('.rf-vtt-token.current').count(),
    round: (await page.locator('[data-test=vtt-round]').innerText()).trim()
  };
  const firstCurrent = await page.locator('[data-test=vtt-combatant][data-current="1"]').innerText();
  await page.locator('[data-test=vtt-next-turn]').click();
  await page.waitForTimeout(800);
  combatUi.turnMoved = firstCurrent !== await page.locator('[data-test=vtt-combatant][data-current="1"]').innerText();
  // The hero's hit points from the token: 3 damage, then 3 healed, the quick sheet follows both
  const heroToken = page.locator('[data-test=vtt] [data-test=map-token][data-label="Eroe di prova"]');
  await heroToken.click();
  await page.locator('[data-test=map-token-card]').waitFor({ timeout: 15000 });
  await page.locator('[data-test=map-token-sheet]').click();
  await page.locator('[data-test=vtt-quick-sheet-hp]').waitFor({ timeout: 30000 });
  const hpText = async () => (await page.locator('[data-test=vtt-quick-sheet-hp] strong').innerText()).trim();
  const waitHp = async (not) => { for (let i = 0; i < 60 && (await hpText()) === not; i++) await page.waitForTimeout(250); return hpText(); };
  combatUi.heroHp = [await hpText()];
  await page.locator('[data-test=map-token-tab-hp]').click();
  await page.locator('[data-test=map-token-hp-amount]').fill('3');
  await page.locator('[data-test=map-token-damage]').click();
  combatUi.heroHp.push(await waitHp(combatUi.heroHp[0]));
  await page.locator('[data-test=map-token-hp-amount]').fill('3');
  await page.locator('[data-test=map-token-heal]').click();
  combatUi.heroHp.push(await waitHp(combatUi.heroHp[1]));
  if (combatUi.heroHp[0] === combatUi.heroHp[1] || combatUi.heroHp[2] !== combatUi.heroHp[0]) throw new Error(`the hero's hit points did not follow: ${JSON.stringify(combatUi.heroHp)}`);
  ok(`hero's hit points from the table: ${combatUi.heroHp.join(' → ')}`);
  // Height: the hero flies 3 m up (a badge on its token), then lands
  await page.locator('[data-test=map-token-tab-height]').click();
  await page.locator('[data-test=map-token-movement][data-movement=Fly]').click();
  await page.locator('[data-test=map-token-height-up2]').click();
  await heroToken.locator('[data-test=map-token-height]').waitFor({ timeout: 15000 });
  const heroHeight = (await heroToken.locator('[data-test=map-token-height]').innerText()).trim();
  const heroAirborne = await heroToken.evaluate((el) => el.classList.contains('airborne'));
  await page.locator('[data-test=map-token-height-ground]').click();
  await heroToken.locator('[data-test=map-token-height]').waitFor({ state: 'detached', timeout: 15000 });
  if (heroHeight !== '+3 m' || !heroAirborne) throw new Error(`height: badge "${heroHeight}" airborne=${heroAirborne}`);
  ok('height: the hero flies 3 m up (badge and shadow on its token) and lands again');
  if (await page.locator('.rf-vtt-card-close').count()) await page.locator('.rf-vtt-card-close').click();
  const goblin1 = page.locator('[data-test=vtt] [data-test=map-token][data-label="Goblin 1"]');
  await goblin1.click();
  await page.locator('[data-test=map-token-card]').waitFor({ timeout: 15000 });
  await page.locator('[data-test=map-token-conditions-tab]').click();
  await page.locator('[data-test=map-token-condition][data-key=prone]').click();
  await page.locator('[data-test=map-token-tab-hp]').click();
  await page.locator('[data-test=map-token-hp-amount]').fill('5');
  await page.locator('[data-test=map-token-damage]').click();
  // Its quick sheet on the side: the hit points just set, a check rolled from an ability
  await page.locator('[data-test=map-token-sheet]').click();
  await page.locator('[data-test=vtt-quick-sheet] [data-test=map-token-roll]').first().waitFor({ timeout: 30000 });
  combatUi.sheetHp = (await page.locator('[data-test=vtt-quick-sheet-hp]').innerText()).replace(/\s+/g, ' ').trim();
  combatUi.sheetAbilities = await page.locator('[data-test=vtt-quick-sheet] [data-test=map-token-roll]').count();
  await page.locator('[data-test=vtt-quick-sheet] [data-test=map-token-roll]').first().click();
  combatUi.rollTray = await page.locator('[data-test=sheet-last-roll]').waitFor({ timeout: 8000 }).then(() => 1, () => 0);
  // Its actions in their tab: the attacks of the statblock rolled from here
  combatUi.sheetTabs = (await page.locator('[data-test=vtt-quick-sheet-tab]').evaluateAll((els) => els.map((e) => e.dataset.tab))).join(',');
  await page.locator('[data-test=vtt-quick-sheet-tab][data-tab=actions]').click();
  combatUi.sheetAttacks = await page.locator('[data-test=vtt-quick-sheet] [data-test=map-token-attack]').count();
  await shot(page, 'vtt-sheet-actions', null);
  // An attack aimed from the sheet: the bar over the map, the attacker and the others marked by reach, a click on another
  // goblin resolves it against its armour class (or says it is out of reach), the bar closed
  await page.locator('[data-test=vtt-quick-sheet] [data-test=map-token-aim]').first().click();
  await page.locator('[data-test=vtt-combat-bar]').waitFor({ timeout: 15000 });
  combatUi.aimSelf = await page.locator('.rf-vtt-token.aim-self').count();
  combatUi.aimLit = await page.locator('.rf-vtt-token.aim-in, .rf-vtt-token.aim-far, .rf-vtt-token.aim-out').count();
  // Each possible target tells its distance (in metres), shown under the pointer
  const aimTarget = page.locator('[data-test=vtt] [data-test=map-token][data-label="Goblin 3"]');
  await aimTarget.hover();
  combatUi.aimTag = (await aimTarget.locator('[data-test=map-aim-tag]').innerText().catch(() => '')).trim();
  await shot(page, 'vtt-aim', null);
  await page.locator('[data-test=vtt] [data-test=map-token][data-label="Goblin 3"]').click();
  await page.waitForTimeout(1500);
  combatUi.aimAfter = (await page.locator('[data-test=vtt-aim-hint]').count()) ? (await page.locator('[data-test=vtt-aim-hint]').innerText()).trim() : 'resolved';
  await shot(page, 'vtt-aim-after', null);
  if (await page.locator('[data-test=vtt-aim-cancel]').count()) await page.locator('[data-test=vtt-aim-cancel]').click();
  // The loot tab of the masters
  combatUi.lootTab = await page.locator('[data-test=vtt-quick-sheet-tab][data-tab=loot]').count();
  // A goblin disarmed: its weapon lies next to it, its card tells what it is and who can take it
  await goblin1.click();
  await page.locator('[data-test=map-token-tab-drop]').click();
  await page.locator('[data-test=map-token-drop-weapon]').first().click();
  await page.locator('[data-test=vtt] .rf-vtt-token.item').first().waitFor({ timeout: 15000 });
  if (await page.locator('.rf-vtt-card-close').count()) await page.locator('.rf-vtt-card-close').click();
  await page.locator('[data-test=vtt] .rf-vtt-token.item').first().click();
  await page.locator('.rf-ground-pop').waitFor({ timeout: 15000 });
  await page.waitForTimeout(800);
  combatUi.ground = {
    stats: await page.locator('[data-test=map-ground-stats] .g-chip').count(),
    take: await page.locator('.rf-ground-pop [data-test=map-token-take], .rf-ground-pop [data-test=map-token-take-far]').count()
  };
  await shot(page, 'vtt-ground', null);
  // The goblin takes it back in hand: the item leaves the map
  await page.locator('[data-test=map-token-take-wield]').click();
  combatUi.ground.back = await page.locator('[data-test=vtt] .rf-vtt-token.item').waitFor({ state: 'detached', timeout: 15000 }).then(() => 1, () => 0);
  await page.locator('[data-test=vtt-quick-sheet-tab][data-tab=general]').click();
  await page.waitForTimeout(600);
  combatUi.goblinConditions = (await goblin1.locator('[data-test=map-token-conditions]').textContent()).trim();
  combatUi.goblinRing = await goblin1.locator('[data-test=map-token-hp-ring] circle').getAttribute('stroke-dasharray');
  await shot(page, 'vtt-combat', null);
  if (await page.locator('.rf-vtt-card-close').count()) await page.locator('.rf-vtt-card-close').click();
  await page.locator('[data-test=vtt-end-combat]').click();
  await page.locator('[data-test=vtt-init-idle]').waitFor({ timeout: 15000 });
  const moving = await page.locator('[data-test=vtt] [data-test=map-token][data-label="Eroe di prova"]').boundingBox();
  await page.mouse.move(moving.x + moving.width / 2, moving.y + moving.height / 2);
  await page.mouse.down();
  await page.mouse.move(moving.x + moving.width / 2, moving.y + moving.height * 1.5, { steps: 4 });
  await page.mouse.move(moving.x + moving.width / 2, moving.y + moving.height * 2.5, { steps: 4 });
  combatUi.moveLabel = (await page.locator('[data-test=map-move-label]').textContent())?.trim();
  await page.mouse.up();
  results.push(`INFO vtt combat: ${JSON.stringify(combatUi)}`);
  if (combatUi.combatants !== 4 || combatUi.tokens !== 5 || combatUi.current !== 1 || !/^Round\s+\d+$/i.test(combatUi.round) || !combatUi.turnMoved
    || combatUi.aimSelf !== 1 || combatUi.aimLit < 1 || !/^[0-9]+(,[0-9])? m/.test(combatUi.aimTag ?? '') || combatUi.lootTab !== 1 || combatUi.ground?.take !== 1 || combatUi.ground?.back !== 1 || !(combatUi.ground?.stats >= 2)
    || combatUi.rollTray !== 1 || combatUi.sheetAttacks < 1 || !combatUi.sheetTabs.startsWith('general,actions') || !/ 2\/\d+$/.test(combatUi.sheetHp ?? '') || combatUi.sheetAbilities !== 6 || combatUi.goblinConditions !== 'Prn' || combatUi.goblinRing !== '28.57 100' || !/^3 \/ \d+(,\d)? m$/.test(combatUi.moveLabel ?? '')) throw new Error(`unexpected combat: ${JSON.stringify(combatUi)}`);
  ok('virtual tabletop combat: the encounter started on the map (four in the initiative order, tokens for the goblins), the turn passed on, a goblin knocked prone and down to 2 hit points with its initiative rolled from its card, the fight ended, the hero\'s move showing 3 m against its speed');
  // The initiative bar: a fight asked with the tokens on the map, the hero rolls its own initiative, a goblin leaves the
  // fight from its toolbar, the others are rolled at once and the fight starts; then the dice and the log over the map
  await page.locator('[data-test=vtt-quick-combat]').click();
  await page.locator('[data-test=vtt-init-roll] [data-test=vtt-combatant]').first().waitFor({ timeout: 15000 });
  const initUi = { rows: await page.locator('[data-test=vtt-combatant]').count(), unrolled: await page.locator('[data-test=vtt-roll-init]').count() };
  const heroChip = page.locator('[data-test=vtt-combatant]', { hasText: 'Eroe di prova' });
  await heroChip.locator('[data-test=vtt-roll-init]').click();
  await page.waitForFunction(() => {
    const chip = [...document.querySelectorAll('[data-test=vtt-combatant]')].find((r) => r.textContent.includes('Eroe di prova'));
    return chip && chip.querySelector('[data-test=vtt-init-input]').value !== '';
  }, null, { timeout: 15000 }).catch(() => {});
  initUi.heroInit = await heroChip.locator('[data-test=vtt-init-input]').inputValue();
  await shot(page, 'vtt-initiative', null);
  await page.locator('[data-test=vtt] [data-test=map-token][data-label="Goblin 2"]').click();
  await page.locator('[data-test=map-token-fight]').click();
  await page.waitForTimeout(1500);
  initUi.afterLeave = await page.locator('[data-test=vtt-combatant]').count();
  await page.locator('.rf-vtt-card-close').click();
  await page.locator('[data-test=vtt-roll-all]').click();
  await page.waitForFunction(() => document.querySelectorAll('[data-test=vtt-roll-init]').length === 0, null, { timeout: 30000 }).catch(() => {});
  initUi.leftToRoll = await page.locator('[data-test=vtt-roll-init]').count();
  await page.locator('[data-test=vtt-begin]').click();
  await page.locator('[data-test=vtt-init-fight]').waitFor({ timeout: 15000 });
  initUi.lives = await page.locator('[data-test=vtt-combatant-life]').count();
  await page.locator('[data-test=vtt-show-health]').click();
  await page.waitForFunction(() => document.querySelector('[data-test=vtt-show-health]')?.getAttribute('aria-pressed') === 'true', null, { timeout: 15000 }).catch(() => {});
  initUi.healthShown = await page.locator('[data-test=vtt-show-health]').getAttribute('aria-pressed');
  await shot(page, 'vtt-initiative-fight', null);
  await page.locator('[data-test=vtt-init-collapse]').click();
  initUi.collapsed = await page.locator('[data-test=vtt-init-fight] [data-test=vtt-combatant]').count();
  await page.locator('[data-test=vtt-init-collapse]').click();
  // The order as a column on the left, then back in a line
  await page.locator('[data-test=vtt-init-layout]').click();
  initUi.vertical = await page.locator('.rf-init-widget.vertical [data-test=vtt-combatant]').count();
  await shot(page, 'vtt-initiative-vertical', null);
  await page.locator('[data-test=vtt-init-layout]').click();
  await page.locator('[data-test=vtt-end-combat]').click();
  await page.locator('[data-test=vtt-quick-combat]').waitFor({ timeout: 15000 });
  await page.locator('[data-test=vtt-dock-dice]').click();
  await page.locator('[data-test=vtt-dock-log]').click();
  await page.locator('[data-test=vtt-dice-card] [data-test=roll-go]').click();
  initUi.diceTray = await page.locator('[data-test=sheet-last-roll]').waitFor({ timeout: 8000 }).then(() => 1, () => 0);
  await page.waitForTimeout(500);
  // The roll lands in the log card at once
  initUi.logged = await page.locator('[data-test=vtt-log-card] [data-test=roll]').first().waitFor({ timeout: 8000 }).then(() => 1, () => 0);
  await shot(page, 'vtt-dice', null);
  await page.locator('[data-test=vtt-dock-collapse]').click();
  initUi.minimized = await page.locator('[data-test=vtt-dice-card] [data-test=roll-go]').count();
  await page.locator('[data-test=vtt-dock-collapse]').click();
  // The log pinned in the side panel, the panel folded to a rail and opened again, the log back over the map
  await page.locator('[data-test=vtt-log-card] [data-test=rolls-log-pin]').click();
  await page.locator('[data-test=vtt-drawer] [data-test=campaign-rolls]').waitFor({ timeout: 10000 });
  initUi.pinned = await page.locator('[data-test=vtt-tab-log]').count();
  await page.locator('[data-test=vtt-drawer-fold]').click();
  initUi.rail = await page.locator('.rf-vtt-drawer.folded').count();
  await page.locator('[data-test=vtt-drawer-unfold]').click();
  await page.locator('[data-test=vtt-drawer] [data-test=rolls-log-pin]').click();
  await page.locator('[data-test=vtt-log-card] [data-test=campaign-rolls]').waitFor({ timeout: 10000 });
  await page.locator('[data-test=rolls-console-close]').click();
  await page.locator('[data-test=rolls-log-close]').click();
  if (initUi.vertical < 4 || initUi.pinned !== 1 || initUi.rail !== 1) throw new Error(`initiative layout or pinned log: ${JSON.stringify(initUi)}`);
  results.push(`INFO vtt initiative: ${JSON.stringify(initUi)}`);
  if (initUi.rows !== 5 || initUi.unrolled !== 5 || !/^\d+$/.test(initUi.heroInit) || initUi.afterLeave !== 4 || initUi.leftToRoll !== 0 || initUi.lives < 4
    || initUi.healthShown !== 'true' || initUi.collapsed !== 0 || initUi.diceTray !== 1 || initUi.logged !== 1 || initUi.minimized !== 0) throw new Error(`unexpected initiative: ${JSON.stringify(initUi)}`);
  ok('virtual tabletop initiative: asked for the five tokens on the map (none rolled yet), the hero rolling its own initiative, a goblin leaving from its toolbar, the rest rolled at once and the fight started with the hit points in the bar, the enemies\' health shown to the players, the bar collapsed; the dice console and the shared log floating over the map, shrunk from the dock');
  // Objects: a door placed from the tokens panel, opened from its toolbar, then locked (it no longer opens)
  await page.locator('[data-test=vtt-tool-tokens]').click();
  await page.locator('[data-test=map-add-prop][data-type=Door]').click();
  const door = page.locator('[data-test=vtt] [data-test=map-token]:has([data-test=map-prop])');
  await door.waitFor({ timeout: 15000 });
  await page.locator('[data-test=vtt-tool-tokens]').click();
  await door.click();
  const propUi = { before: await door.locator('[data-test=map-prop]').getAttribute('data-state') };
  await page.locator('[data-test=map-prop-use]').click();
  await page.waitForTimeout(800);
  propUi.opened = await door.locator('[data-test=map-prop]').getAttribute('data-state');
  await page.locator('[data-test=map-token-tab-state]').click();
  await page.locator('[data-test=map-prop-state][data-state=Locked]').click();
  await page.waitForTimeout(800);
  propUi.locked = await door.locator('[data-test=map-prop]').getAttribute('data-state');
  propUi.stuck = await page.locator('[data-test=map-prop-stuck]').count();
  await shot(page, 'vtt-door', null);
  await page.locator('.rf-vtt-card-close').click();
  results.push(`INFO vtt objects: ${JSON.stringify(propUi)}`);
  if (propUi.before !== 'Closed' || propUi.opened !== 'Open' || propUi.locked !== 'Locked' || propUi.stuck !== 1) throw new Error(`unexpected objects: ${JSON.stringify(propUi)}`);
  ok('virtual tabletop objects: a door placed from the tokens panel, opened from its toolbar, then locked so it no longer opens');
  // A handout written from the table: one language at a time (a dot where something is written), saved, listed as a card
  await page.locator('[data-test=vtt-tool-handouts]').click();
  await page.locator('[data-test=handout-new]').click();
  await page.locator('[data-test=handout-title-it]').fill('Lettera del borgomastro');
  await page.locator('[data-test=handout-body-it]').fill('Il **ponte** crolla a mezzanotte.');
  await page.locator('[data-test=handout-tab-en]').click();
  const hoUi = {
    itVisible: await page.locator('[data-test=handout-title-it]').isVisible(),
    enVisible: await page.locator('[data-test=handout-title-en]').isVisible(),
    dots: await page.locator('[data-test=handout-form] .rf-ho-dot.filled').count()
  };
  await shot(page, 'vtt-handout-form', '[data-test=campaign-handouts]');
  await page.locator('[data-test=handout-save]').click();
  await page.locator('[data-test=handout-row]', { hasText: 'Lettera del borgomastro' }).waitFor({ timeout: 15000 });
  hoUi.count = (await page.locator('[data-test=handouts-count]').innerText()).trim();
  await page.locator('[data-test=handout-row]', { hasText: 'Lettera del borgomastro' }).locator('[data-test=handout-delete]').click();
  await page.locator('[data-test=handout-row]', { hasText: 'Lettera del borgomastro' }).waitFor({ state: 'detached', timeout: 15000 });
  await page.locator('[data-test=vtt-tool-handouts]').click();
  results.push(`INFO vtt handout: ${JSON.stringify(hoUi)}`);
  if (hoUi.itVisible || !hoUi.enVisible || hoUi.dots !== 1 || hoUi.count === '0') throw new Error(`unexpected handout form: ${JSON.stringify(hoUi)}`);
  ok('virtual tabletop handouts: written one language at a time from the table, saved as a card, removed');
  // A chest dragged from the tokens panel onto the map lands on the cell under the pointer (not on the first free one),
  // then is removed
  await page.locator('[data-test=vtt-tool-tokens]').click();
  await page.locator('[data-test=map-add-prop][data-type=Chest]').waitFor({ timeout: 10000 });
  await page.waitForTimeout(1000);
  let chest, dropUi;
  // On a slow runner the map can still be settling when the drop lands (it fell on the first free cell once): one more try
  for (let attempt = 0; attempt < 2; attempt++) {
    const stageBox = await page.locator('[data-test=vtt] [data-test=map-stage]').boundingBox();
    const boardBox = await page.locator('[data-test=vtt] [data-board]').boundingBox();
    const heroBox = await page.locator('[data-test=vtt] [data-test=map-token][data-label="Eroe di prova"]').boundingBox();
    // Two cells from the hero towards the middle of the map's visible part (always on the map, never under the hero)
    const seen = {
      left: Math.max(stageBox.x, boardBox.x), right: Math.min(stageBox.x + stageBox.width, boardBox.x + boardBox.width),
      top: Math.max(stageBox.y, boardBox.y), bottom: Math.min(stageBox.y + stageBox.height, boardBox.y + boardBox.height)
    };
    const heroMid = { x: heroBox.x + heroBox.width / 2, y: heroBox.y + heroBox.height / 2 };
    const dropPoint = {
      x: heroMid.x + (heroMid.x < (seen.left + seen.right) / 2 ? 2 : -2) * heroBox.width,
      y: heroMid.y + (heroMid.y < (seen.top + seen.bottom) / 2 ? 1 : -1) * heroBox.height
    };
    // The drag and drop of the browser, as its events (a mouse drag can end as a plain click on a busy runner)
    await page.evaluate(({ x, y }) => {
      const chip = document.querySelector('[data-test=map-add-prop][data-type=Chest]');
      const stage = document.querySelector('[data-test=vtt] [data-test=map-stage]');
      const data = new DataTransfer();
      chip.dispatchEvent(new DragEvent('dragstart', { bubbles: true, cancelable: true, dataTransfer: data }));
      for (const type of ['dragenter', 'dragover', 'drop']) {
        stage.dispatchEvent(new DragEvent(type, { bubbles: true, cancelable: true, clientX: x, clientY: y, dataTransfer: data }));
      }
      chip.dispatchEvent(new DragEvent('dragend', { bubbles: true, cancelable: true, dataTransfer: data }));
    }, dropPoint);
    chest = page.locator('[data-test=vtt] [data-test=map-token][data-label="Forziere"]');
    await chest.waitFor({ timeout: 15000 });
    const chestBox = await chest.boundingBox();
    // Measured from the hero, as both are now: the table may have scrolled the map meanwhile (it did once, both tokens
    // moved by the same few cells on the screen)
    const heroNow = await page.locator('[data-test=vtt] [data-test=map-token][data-label="Eroe di prova"]').boundingBox();
    const shift = { x: heroNow.x - heroBox.x, y: heroNow.y - heroBox.y };
    dropUi = {
      off: Math.round(Math.hypot(chestBox.x + chestBox.width / 2 - shift.x - dropPoint.x, chestBox.y + chestBox.height / 2 - shift.y - dropPoint.y)),
      cell: Math.round(heroBox.width),
      drop: [Math.round(dropPoint.x), Math.round(dropPoint.y)],
      landed: [Math.round(chestBox.x + chestBox.width / 2), Math.round(chestBox.y + chestBox.height / 2)],
      scrolled: [Math.round(shift.x), Math.round(shift.y)],
      hint: await page.locator('[data-test=map-drag-hint]').count()
    };
    if (dropUi.off <= dropUi.cell || attempt === 1) break;
    results.push(`INFO vtt drop retried: ${JSON.stringify(dropUi)}`);
    await page.locator('[data-test=vtt-tool-tokens]').click();
    await chest.click();
    await page.locator('[data-test=map-token-tab-more]').click();
    await page.locator('[data-test=map-token-remove]').click();
    await chest.waitFor({ state: 'detached', timeout: 15000 });
    await page.locator('[data-test=vtt-tool-tokens]').click();
    await page.locator('[data-test=map-add-prop][data-type=Chest]').waitFor({ timeout: 10000 });
    await page.waitForTimeout(2000);
  }
  await page.locator('[data-test=vtt-tool-tokens]').click();
  await chest.click();
  await page.locator('[data-test=map-token-tab-more]').click();
  await page.locator('[data-test=map-token-remove]').click();
  await chest.waitFor({ state: 'detached', timeout: 15000 });
  results.push(`INFO vtt drop: ${JSON.stringify(dropUi)}`);
  if (dropUi.off > dropUi.cell || dropUi.hint !== 1) throw new Error(`a token dragged onto the map is not where it was dropped: ${JSON.stringify(dropUi)}`);
  ok('virtual tabletop: a chest dragged from the tokens panel lands on the cell where it is dropped');
  // A long rest from the hero's quick sheet: saved on its sheet, the hit points full
  await page.locator('[data-test=vtt] [data-test=map-token][data-label="Eroe di prova"]').click();
  await page.locator('[data-test=map-token-sheet]').click();
  await page.locator('[data-test=map-token-long-rest]').waitFor({ timeout: 30000 });
  await page.locator('[data-test=map-token-short-rest]').click();
  await page.locator('[data-test=vtt-rest-dialog]').waitFor({ timeout: 15000 });
  const restUi = { shortHp: (await page.locator('[data-test=vtt-rest-hp]').innerText()).trim() };
  await page.locator('[data-test=vtt-rest-done]').click();
  await page.locator('[data-test=vtt-rest-dialog]').waitFor({ state: 'detached', timeout: 15000 });
  await page.locator('[data-test=map-token-long-rest]').click();
  await page.locator('[data-test=vtt-rest-done]').click();
  await page.locator('[data-test=vtt-rest-dialog]').waitFor({ state: 'detached', timeout: 15000 });
  restUi.sheetHp = (await page.locator('[data-test=vtt-quick-sheet-hp] strong').innerText()).trim();
  await page.locator('.rf-vtt-card-close').click();
  results.push(`INFO vtt rests: ${JSON.stringify(restUi)}`);
  const [restNow, restMax] = restUi.sheetHp.split('/');
  if (!/^\d+ \/ \d+$/.test(restUi.shortHp) || restNow !== restMax) throw new Error(`unexpected rests: ${JSON.stringify(restUi)}`);
  ok('virtual tabletop rests: a short and a long rest from the hero\'s quick sheet, saved on its sheet with the hit points full');
  // A copy of the hero: an NPC of its own with the hero's sheet (its quick sheet opens, it can join a fight)
  await page.locator('[data-test=vtt] [data-test=map-token][data-label="Eroe di prova"]').click();
  await page.locator('[data-test=map-token-tab-more]').click();
  await page.locator('[data-test=map-token-duplicate]').click();
  const copyToken = page.locator('[data-test=vtt] [data-test=map-token][data-label="Eroe di prova (copia)"]');
  await copyToken.waitFor({ timeout: 15000 });
  await page.locator('.rf-vtt-card-close').click().catch(() => {});
  await copyToken.click();
  const copyUi = { sheet: await page.locator('[data-test=map-token-sheet]').count(), fight: await page.locator('[data-test=map-token-fight]').count() };
  await page.locator('[data-test=map-token-sheet]').click();
  copyUi.abilities = await page.locator('[data-test=vtt-quick-sheet] [data-test=map-token-roll]').first().waitFor({ timeout: 30000 }).then(() => 1, () => 0);
  copyUi.tabs = await page.locator('[data-test=vtt-tab-sheet]').count();
  await page.locator('[data-test=vtt-tab-sheet-close]').first().click();
  copyUi.tabsAfter = await page.locator('[data-test=vtt-tab-sheet]').count();
  await page.locator('.rf-vtt-card-close').click();
  results.push(`INFO vtt copy: ${JSON.stringify(copyUi)}`);
  if (copyUi.sheet !== 1 || copyUi.fight !== 1 || copyUi.abilities !== 1 || copyUi.tabs < 1 || copyUi.tabsAfter !== copyUi.tabs - 1) throw new Error(`unexpected copy: ${JSON.stringify(copyUi)}`);
  ok('virtual tabletop copy of a character: an NPC with the hero\'s sheet that can join a fight; the side panel keeps one closable tab per sheet');
  // The master starts the table: the top bar says it is open, the campaign shows the way in first, the list marks it
  await page.locator('[data-test=vtt-table-start]').click();
  await page.locator('[data-test=vtt-table-open]').waitFor({ timeout: 15000 });
  // The table screen: a second window of the master's table, for the players round it (no master tools, no way out)
  const [screen] = await Promise.all([context.waitForEvent('page'), page.locator('[data-test=vtt-screen-open]').click()]);
  await screen.locator('[data-test=vtt-screen-badge]').waitFor({ timeout: 120000 });
  const screenUi = {
    url: new URL(screen.url()).search,
    masterTools: await screen.locator('[data-test=vtt-table-start], [data-test=vtt-table-close], [data-test=vtt-screen-open], [data-test=map-preview-players]').count(),
    back: await screen.locator('[data-test=vtt-back]').count(),
    touch: await screen.locator('[data-test=vtt-screen-touch]').count(),
    fullscreen: await screen.locator('[data-test=vtt-screen-fullscreen]').count()
  };
  await shot(screen, 'table-screen', null);
  await screen.close();
  results.push(`INFO table screen: ${JSON.stringify(screenUi)}`);
  if (screenUi.url !== '?screen=table' || screenUi.masterTools !== 0 || screenUi.back !== 0 || screenUi.touch !== 1 || screenUi.fullscreen !== 1)
    throw new Error(`unexpected table screen: ${JSON.stringify(screenUi)}`);
  ok('table screen: a second window of the master\'s table shows it as the players see it, with touch and full screen, no master tools');
  await page.locator('[data-test=vtt-back]').click();
  await page.locator('[data-test=campaign-title]').waitFor({ timeout: 30000 });
  await page.locator('[data-test=campaign-live]').waitFor({ timeout: 15000 });
  const liveUi = { banner: (await page.locator('[data-test=campaign-live]').innerText()).replace(/\s+/g, ' ').trim() };
  await shot(page, 'campaign-live', null);
  await page.goto(`${base}/campaigns`);
  await page.locator('[data-test=campaign-card]').first().waitFor({ timeout: 30000 });
  liveUi.badges = await page.locator('[data-test=campaign-card-live]').count();
  // Opened by this account: no notice for the one who opened it
  liveUi.notices = await page.locator('[data-test=live-notice]').count();
  await page.goto(campaignUrl);
  await page.locator('[data-test=campaign-live-join]').click();
  await page.locator('[data-test=vtt-table-close]').click();
  await page.locator('[data-test=vtt-table-start]').waitFor({ timeout: 15000 });
  await page.locator('[data-test=vtt-back]').click();
  await page.locator('[data-test=campaign-title]').waitFor({ timeout: 30000 });
  liveUi.closed = await page.locator('[data-test=campaign-live]').count();
  results.push(`INFO live table: ${JSON.stringify(liveUi)}`);
  if (!/Sessione in corso/i.test(liveUi.banner) || !/Entra al tavolo/i.test(liveUi.banner) || liveUi.badges !== 1 || liveUi.notices !== 0 || liveUi.closed !== 0)
    throw new Error(`unexpected live table: ${JSON.stringify(liveUi)}`);
  ok('table started by the master: "Tavolo aperto" in the top bar, "Sessione in corso" with "Entra al tavolo" at the top of the campaign, "Al tavolo ora" on its card, no notice to the master who opened it; closed, the banner goes');
  // From the sheet, the owner takes the character out of the campaign
  await page.goto(sheetUrl);
  await page.locator('[data-test=sheet-campaign]').click();
  await page.locator('[data-test=sheet-campaign-leave]').click();
  await page.locator('[data-test=sheet-campaign-note]', { hasText: 'ha lasciato' }).waitFor({ timeout: 15000 });
  campaignUi.leftFromSheet = await page.locator('[data-test=sheet-campaign-bring]').count();
  await openCampaign(page, campaignUrl);
  await page.locator('[data-test=campaign-tab-characters]').click();
  await page.locator('[data-test=campaign-characters-empty]').waitFor({ timeout: 15000 });
  await page.locator('[data-test=campaign-tab-overview]').click();
  await page.locator('[data-test=campaign-delete]').click();
  await page.locator('[data-test=campaign-confirm-yes]').click();
  await page.waitForURL(/\/campaigns$/, { timeout: 15000 });
  // The 3D dice: switched on for this test (automated browsers keep the flat dice), a test throw lands on the screen
  await page.goto(`${base}/account`);
  await page.evaluate(() => localStorage.setItem('rf-dice3d-test', '1'));
  await page.reload();
  // The 3D dice and the visual effects: the device tab
  await page.locator('[data-test=account-tab-device]').click();
  await page.locator('[data-test=account-dice3d]').waitFor({ timeout: 30000 });
  await page.locator('[data-test=dice3d-test]').waitFor({ timeout: 15000 });
  const dice3dUnavailable = await page.locator('[data-test=dice3d-unavailable]').count();
  if (dice3dUnavailable === 0) {
    await page.locator('[data-test=dice3d-color]').nth(4).click();
    await page.locator('[data-test=dice3d-test]').click();
    await page.locator('#rf-dice3d.shown canvas').waitFor({ timeout: 30000 });
    await page.waitForTimeout(3500);
    await shot(page, 'dice3d');
    const saved = await page.evaluate(() => JSON.parse(localStorage.getItem('rf-dice3d') || '{}').color);
    if (saved !== 'emerald') throw new Error(`the dice colour was not kept: ${saved}`);
    ok('3D dice: the colour is kept on the device, a test throw draws the dice over the page');
    // A colour of one's own (RGB), the special dice locked until their mission is completed
    await page.locator('[data-test=dice3d-hex]').fill('#22c55e');
    await page.locator('[data-test=dice3d-hex]').press('Enter');
    await page.locator('[data-test=dice3d-hex]').blur();
    await page.waitForFunction(() => JSON.parse(localStorage.getItem('rf-dice3d') || '{}').color === '#22c55e', null, { timeout: 15000 });
    const lockedSkins = await page.locator('[data-test=dice3d-skin]:disabled').count();
    // The secret dice this account has earned along the way (the smoke test reaches some missions): read on the trophies tab
    await page.locator('[data-test=account-tab-achievements]').click();
    await page.locator('[data-test=account-achievements] [data-test=achievement]').first().waitFor({ timeout: 30000 });
    const secretEarned = await page.locator('[data-test=account-achievements] [data-test=achievement][data-hidden=true][data-earned=true]').count();
    await page.locator('[data-test=account-tab-device]').click();
    await page.locator('[data-test=dice3d-grid]').waitFor({ timeout: 15000 });
    const codeField = await page.locator('[data-test=dice3d-code]').count();
    await shot(page, 'dice3d-settings', '[data-test=account-dice3d]');
    const gallery = {
      locked: lockedSkins,
      cards: await page.locator('[data-test=dice3d-grid] .rf-d3d-card').count(),
      secretPill: await page.locator('[data-test=dice3d-filter][data-filter=secret]').count(),
      active: (await page.locator('[data-test=dice3d-active-name]').innerText()).trim(),
      codeField,
      // Only the secret dice already earned show
      secretEarned
    };
    results.push(`INFO 3D dice gallery: ${JSON.stringify(gallery)}`);
    if (gallery.locked !== 3 || gallery.cards !== 12 + gallery.secretEarned || gallery.secretPill !== (gallery.secretEarned > 0 ? 1 : 0)
      || gallery.codeField !== 0 || !gallery.active.includes('#22c55e')) throw new Error(`unexpected dice gallery (the secret dice must not show): ${JSON.stringify(gallery)}`);
    ok('3D dice: a colour of one\'s own is kept, the special dice wait for their mission, the secret ones show only once earned, no codes');
    // The critical moment of a special die (a natural 20), drawn on its own canvas over the page
    const crit = page.evaluate(() => window.rfDice3d.critical('arcane', true));
    await page.locator('.rf-dice3d-fx.shown').waitFor({ timeout: 10000 });
    await page.waitForTimeout(700);
    await shot(page, 'dice3d-critical');
    await crit;
    await page.locator('.rf-dice3d-fx.shown').waitFor({ state: 'detached', timeout: 10000 }).catch(() => { });
    const critHidden = await page.locator('.rf-dice3d-fx.shown').count();
    if (critHidden !== 0) throw new Error('the critical effect did not end');
    ok('3D dice: the critical effect of a special die plays over the page and ends by itself');
  } else {
    results.push('INFO 3D dice: no WebGL in this browser, the flat dice stay');
  }
  await page.evaluate(() => localStorage.removeItem('rf-dice3d-test'));
  // The achievements of the profile: the three missions of the special dice always shown, with their progress
  await page.locator('[data-test=account-tab-achievements]').click();
  await page.locator('[data-test=account-achievements] [data-test=achievement]').first().waitFor({ timeout: 30000 });
  const achievementsUi = await page.evaluate(() => ({
    keys: [...document.querySelectorAll('[data-test=account-achievements] [data-test=achievement]')].map((a) => a.dataset.key),
    bars: document.querySelectorAll('[data-test=account-achievements] .rf-ach-progress-row').length,
    sealed: document.querySelectorAll('[data-test=account-achievements] [data-test=achievement-sealed]').length,
    secretEarned: document.querySelectorAll('[data-test=account-achievements] [data-test=achievement][data-hidden=true][data-earned=true]').length,
    count: document.querySelector('[data-test=achievements-count]')?.textContent.trim(),
    // The die on the corner: on every achievement that unlocks a die, on none of the trophies of the shelf
    dieBadges: document.querySelectorAll('[data-test=account-achievements] [data-test=achievement][data-die=true] [data-test=achievement-die]').length,
    withDie: document.querySelectorAll('[data-test=account-achievements] [data-test=achievement][data-die=true]').length,
    shelf: document.querySelectorAll('[data-test=account-achievements] [data-test=achievement][data-die=false]').length,
    shelfBadges: document.querySelectorAll('[data-test=account-achievements] [data-test=achievement][data-die=false] [data-test=achievement-die]').length
  }));
  await shot(page, 'achievements', '[data-test=account-achievements]');
  results.push(`INFO achievements: ${JSON.stringify(achievementsUi)}`);
  if (!['ember', 'stardust', 'dawn'].every((k) => achievementsUi.keys.includes(k)) || achievementsUi.sealed + achievementsUi.secretEarned !== 12
    || !/\/ 34/.test(achievementsUi.count ?? '') || achievementsUi.dieBadges !== achievementsUi.withDie || achievementsUi.withDie < 3
    || achievementsUi.shelf !== 19 || achievementsUi.shelfBadges !== 0) throw new Error(`unexpected achievements: ${JSON.stringify(achievementsUi)}`);
  ok('achievements: the profile shows the missions of the special dice with their progress and a die on the corner, the 19 trophies of the shelf without, the secret ones still to find as sealed cards');
  // Visual effects: switched off they stop the flashes on the whole page; full again, a preview bursts on the canvas
  await page.locator('[data-test=account-tab-device]').click();
  await page.locator('[data-test=account-fx]').waitFor({ timeout: 15000 });
  await page.locator('[data-test=fx-level]').nth(2).click();
  const fxOff = await page.evaluate(() => document.documentElement.classList.contains('rf-fx-off'));
  await page.locator('[data-test=fx-level]').nth(0).click();
  const fxOn = await page.evaluate(() => !document.documentElement.classList.contains('rf-fx-off') && localStorage.getItem('rf-fx') === 'full');
  await page.locator('[data-test=fx-preview]').first().click();
  const fxCanvas = await page.locator('canvas.rf-fx-layer').count();
  await page.waitForTimeout(250);
  await shot(page, 'fx-preview');
  if (!fxOff || !fxOn || fxCanvas !== 1) throw new Error(`visual effects: off ${fxOff}, full ${fxOn}, canvas ${fxCanvas}`);
  ok('visual effects: off stops the flashes, full again bursts particles on the canvas');
  // The bin: the deleted campaign is there, restored it opens again; deleted again, it is purged for good
  await page.goto(`${base}/account?tab=content`);
  await page.locator('[data-test=account-trash-open]').click();
  const binRow = page.locator('[data-test=trash-entry]', { hasText: 'Tavola di prova' });
  await binRow.waitFor({ timeout: 30000 });
  campaignUi.binKind = (await page.locator('[data-test=trash-kind]', { has: binRow }).locator('.rf-hb-kicker').innerText()).trim();
  await shot(page, 'trash', 'main');
  await binRow.locator('[data-test=trash-restore]').click();
  await page.locator('[data-test=trash-message]', { hasText: 'ripristinato' }).waitFor({ timeout: 15000 });
  await page.locator('[data-test=trash-message] a').click();
  await page.locator('[data-test=campaign-title]', { hasText: 'Tavola di prova' }).waitFor({ timeout: 30000 });
  campaignUi.restored = true;
  await page.locator('[data-test=campaign-delete]').click();
  await page.locator('[data-test=campaign-confirm-yes]').click();
  await page.waitForURL(/\/campaigns$/, { timeout: 15000 });
  await page.goto(`${base}/trash`);
  await binRow.waitFor({ timeout: 30000 });
  await binRow.locator('[data-test=trash-purge]').click();
  await binRow.locator('[data-test=trash-purge-confirm]').click();
  await binRow.waitFor({ state: 'detached', timeout: 15000 });
  campaignUi.purged = true;
  results.push(`INFO campaign: ${JSON.stringify(campaignUi)}`);
  if (campaignUi.role !== 'Master' || !campaignUi.link || campaignUi.share !== 1 || campaignUi.notes !== 1 || campaignUi.shopCost !== '25 mo' || !/Rubino.*50 mo/.test(campaignUi.treasure ?? '') || campaignUi.mentions !== 1 || campaignUi.secrets !== 1 || campaignUi.progress?.clock !== '2 / 6' || campaignUi.progress?.standing !== 'Cordiale' || campaignUi.clock !== 'Giorno 1 · 09:00'
    || campaignUi.combatants !== 4 || campaignUi.goblins !== 3 || !campaignUi.hero || campaignUi.sheetLink !== 1 || !/^(Facile|Medio|Difficile|Mortale)$/.test(campaignUi.rating) || campaignUi.current !== 1 || campaignUi.calendar !== 'scheduler/index.html' || campaignUi.scheduler !== 'D&D Scheduler'
    || campaignUi.binKind !== 'CAMPAGNE' || !campaignUi.restored || !campaignUi.purged
    || campaignUi.cardButtons !== 0 || !campaignUi.cardOpens || campaignUi.listActions !== 2 || !campaignUi.toggled || campaignUi.noteKinds !== 'Diario di viaggio,Personali,Per i master' || campaignUi.leftFromSheet !== 1
    || !/Prossima sessione/i.test(campaignUi.session) || !/tra 3 giorni/.test(campaignUi.session) || !/Il lich/.test(campaignUi.session)
    || !/Sessione 1/i.test(campaignUi.nextSession) || !/21:00/.test(campaignUi.nextSession) || campaignUi.sheetShared !== 1
    || campaignUi.rolls !== 'Iniziativa,Trappola,Danni della spada' || campaignUi.rollers !== 'Eroe di prova,Master,Master'
    || campaignUi.formula !== '2d20kh1 + 1d6' || campaignUi.afterRoll !== '1d20|+0|0' || campaignUi.tray !== 1 || campaignUi.trapDice !== 3 || campaignUi.revealed !== 0) throw new Error(`unexpected campaign page: ${JSON.stringify(campaignUi)}`);
  ok('campaigns: the creator is the master with an invite link, the character joins the table (the whole card opens the sheet, deactivated and activated again; its card in the list shows the campaign), a journal page, an encounter with three goblins run to round 2, the dice console (d20 with advantage + d6 behind the screen, shown in the tray, then revealed), the character leaves from its sheet, the campaign is deleted, restored from the bin, deleted again and purged');
  await page.goto(sheetUrl);
  await page.locator('[data-test=character-sheet]').waitFor({ timeout: 30000 });
  const [download] = await Promise.all([page.waitForEvent('download', { timeout: 20000 }), page.locator('[data-test=sheet-pdf]').click()]);
  const pdfPath = await download.path();
  const pdfHead = readFileSync(pdfPath).subarray(0, 8).toString('latin1');
  const pdfSize = readFileSync(pdfPath).length;
  copyFileSync(pdfPath, 'shots/character.pdf');

  // Level up into fighter (multiclass): Fighting Style feat and three Weapon Masteries
  await page.locator('[data-test=sheet-levelup]').click();
  await wizardStep('progression');
  await choose('wizard-level-class', /^Guerriero/);
  // The hit die of the new level rolled: for good (the fixed value no longer offered), the same result when clicked again
  const newLevel = page.locator('[data-test=wizard-level-row]').last();
  await newLevel.locator('[data-test=wizard-hp-roll]').click();
  const rolledOnce = (await newLevel.locator('[data-test=wizard-hp-roll]').innerText()).trim();
  await newLevel.locator('[data-test=wizard-hp-roll]').click();
  const hpRollUi = {
    rolled: rolledOnce,
    again: (await newLevel.locator('[data-test=wizard-hp-roll]').innerText()).trim(),
    fixedDisabled: await newLevel.locator('[data-test=wizard-hp-fixed]').isDisabled(),
    cards: await page.locator('[data-test=wizard-level-row]').count(),
    total: (await page.locator('[data-test=wizard-total-level]').innerText()).trim()
  };
  await shot(page, 'wizard-levels', '[data-test=wizard-levels]');
  results.push(`INFO wizard hit die: ${JSON.stringify(hpRollUi)}`);
  if (!/Tirato: \d+/.test(hpRollUi.rolled) || hpRollUi.again !== hpRollUi.rolled || !hpRollUi.fixedDisabled || hpRollUi.cards !== 2 || !/2/.test(hpRollUi.total)) throw new Error(`unexpected hit die roll: ${JSON.stringify(hpRollUi)}`);
  ok('level up: the levels as cards with a summary; the hit die rolled for good, never rolled again');
  await page.locator('[data-test=wizard-fighting-style]').waitFor({ timeout: 15000 });
  await nextOption('wizard-fighting-style');
  await pickFree('[data-test=wizard-mastery]', 3);
  // The masteries by kind of weapon with the A/B comparator, a weapon's card, the recap of the hero at the side
  const masteryUi = {
    groups: await page.locator('[data-test=wizard-mastery-filter]').count(),
    chosen: await page.locator('[data-test=wizard-mastery][aria-pressed=true]').count(),
    recapSteps: await page.locator('[data-test=wizard-recap-step]').count(),
    recapName: (await page.locator('[data-test=wizard-recap-name]').innerText()).trim()
  };
  await shot(page, 'wizard-mastery', '[data-test=wizard-masteries]');
  await page.locator('[data-test=wizard-mastery-info]').first().click();
  await page.locator('[data-test=weapon-detail-modal]').waitFor({ timeout: 10000 });
  await shot(page, 'wizard-weapon-card', '[data-test=weapon-detail-modal]');
  await page.locator('[data-test=weapon-detail-close]').click();
  await shot(page, 'wizard-recap', '[data-test=wizard-recap]');
  results.push(`INFO wizard masteries: ${JSON.stringify(masteryUi)}`);
  if (masteryUi.groups < 3 || masteryUi.chosen !== 3 || masteryUi.recapSteps < 5 || masteryUi.recapName.toLowerCase() !== 'eroe di prova') throw new Error(`unexpected masteries: ${JSON.stringify(masteryUi)}`);
  for (let guard = 0; guard < 6 && await page.locator('[data-test=wizard-forge]').count() === 0; guard++) await next();
  await page.locator('[data-test=wizard-forge]').click();
  await page.locator('[data-test=character-sheet]').waitFor({ timeout: 30000 });
  const classes = (await page.locator('[data-test=sheet-classes]').innerText()).replace(/\s+/g, ' ').trim();
  const levelUpHp = (await page.locator('[data-test=sheet-hp]').innerText()).trim();
  await page.goto(`${base}/characters`);
  const characterCard = (await page.locator('[data-test=character-card]', { hasText: 'Eroe di prova' }).innerText({ timeout: 30000 })).replace(/\s+/g, ' ');
  await page.setViewportSize({ width: 1280, height: 720 });

  results.push(`INFO character: steps 2014="${step2014}" 2024="${step2024}" | spells=${chosenSpells} | AC preview=${previewAc} summary=${summaryAc} sheet=${sheetAc} | HP summary=${summaryHp} sheet=${sheetHp} after 3 damage and reload=${afterReload} after long rest=${afterRest} | tabs=${JSON.stringify(tabs)} | pdf=${pdfHead.trim()} ${pdfSize} bytes | level up: ${classes} HP=${levelUpHp} | card: ${characterCard}`);
  if (!/razza/i.test(step2014) || !/classe/i.test(step2024)) throw new Error('the wizard steps do not follow the edition');
  if (!/Scurovisione 36 m/.test(sheetSenses)) throw new Error(`dwarf darkvision missing on the sheet: ${sheetSenses}`);
  if (sheetName !== 'Eroe di prova' || sheetAc !== summaryAc || sheetHp !== summaryHp || previewAc !== summaryAc) throw new Error('the saved character does not match the wizard');
  if (Number(afterReload) !== Number(sheetHp) - 3 || afterRest !== sheetHp) throw new Error('damage or rest not applied and saved');
  if (tabs.spells !== chosenSpells || tabs.items < 4) throw new Error('spells or inventory missing on the sheet');
  if (tabs.slots !== '2->1') throw new Error(`"use" did not spend a spell slot: ${tabs.slots}`);
  if (!/cambiare tutti/.test(tabs.changes) || tabs.spellbook !== 'written') throw new Error(`spell changes after a long rest: "${tabs.changes}" spellbook=${tabs.spellbook}`);
  if (Number(tabs.ringAc) !== Number(sheetAc) + 1 || !/1\/3/.test(tabs.attunement)) throw new Error(`Ring of Protection: AC ${tabs.ringAc} (was ${sheetAc}), ${tabs.attunement}`);
  ok('magic items: a Ring of Protection worn and attuned adds 1 to AC (attunement 1/3); spells: the long rest opens the changes, the spellbook writes a free spell');
  if (!/mani libere/.test(tabs.hands ?? '') || !/Spadone/.test(tabs.hands ?? '') || tabs.shieldOn !== 0) throw new Error(`two hands: "${tabs.hands}" shield on=${tabs.shieldOn}`);
  if (tabs.torchPaid !== 1 || tabs.torchUse !== 1 || tabs.torchLeft !== 0) throw new Error(`buying and using: paid=${tabs.torchPaid} use=${tabs.torchUse} left=${tabs.torchLeft}`);
  ok('equipment: with a greatsword in hand the shield is refused, and the sheet explains the hands');
  if (!/1,5 metri/.test(tabs.overload ?? '') || !/capacità di carico/.test(tabs.overload ?? '') || tabs.overloadAfter !== 0) throw new Error(`overload notice: "${tabs.overload}" after=${tabs.overloadAfter}`);
  ok('inventory: over the carrying capacity a notice explains the speed of 1.5 m and the limits, and the warning goes once the load is back');
  if (tabs.wand !== '6') throw new Error(`Wand of Magic Missiles: ${tabs.wand} charges left after a cast`);
  ok('magic items: the spell of a wand worn is on the spells tab, and casting it spends a charge (7 → 6)');
  if (!pdfHead.startsWith('%PDF') || pdfSize < 2000) throw new Error('the PDF download is not a PDF');
  if (!/Mago 1/.test(classes) || !/Guerriero 1/.test(classes) || Number(levelUpHp) <= Number(sheetHp)) throw new Error('the level up into fighter was not saved');
  if (!/Mago 1 \/ Guerriero 1/.test(characterCard)) throw new Error(`the list does not show the classes: ${characterCard}`);
  ok('characters: edition-specific steps, 2024 wizard to the end, sheet matches the summary, damage autosaved, long rest, tabs, PDF download, level up into a second class');

  // Rule modules: "Fortuna" written in the effects editor (an ability worth 10 in the array, its points coming back on a
  // long rest), picked for the character in the wizard: a seventh card in the abilities step and on the sheet
  await page.goto(`${base}/modules`);
  await page.locator('[data-test=module-add]').click();
  await page.locator('[data-test=module-editor]').waitFor({ timeout: 30000 });
  await page.locator('[data-test=module-name-it]').fill('Fortuna');
  await page.locator('[data-test=module-name-en]').fill('Luck');
  const effectRows = page.locator('[data-test=effect-row]');
  const pickKind = async (row, label) => {
    await row.locator('[data-test=effect-kind] .rf-custom-select-trigger').click();
    await row.locator('.rf-custom-select-option', { hasText: label }).first().click();
  };
  const typeIn = async (locator, text) => { await locator.fill(text); await locator.press('Tab'); };
  await page.locator('[data-test=effect-add]').click();
  await pickKind(effectRows.nth(0), 'Una caratteristica in più');
  await typeIn(effectRows.nth(0).locator('[data-test=effect-name-it]'), 'Fortuna');
  await typeIn(effectRows.nth(0).locator('[data-test=effect-name-en]'), 'Luck');
  await typeIn(effectRows.nth(0).locator('[data-test=effect-short-it]'), 'FRT');
  await page.locator('[data-test=effect-add]').click();
  await pickKind(effectRows.nth(1), 'Una risorsa con usi');
  await typeIn(effectRows.nth(1).locator('[data-test=effect-name-it]'), 'Punti Fortuna');
  const modulePreviews = await page.locator('[data-test=effect-preview]').allInnerTexts();
  await shot(page, 'module-editor', '[data-test=module-editor]');
  await page.locator('[data-test=module-save]').click();
  await page.locator('[data-test=module-card]', { hasText: 'Fortuna' }).click({ timeout: 30000 });
  await page.locator('[data-test=module-effects]').waitFor({ timeout: 15000 });
  const moduleEffects = (await page.locator('[data-test=module-effects]').innerText()).replace(/\s+/g, ' ').trim();
  await shot(page, 'module-detail', '[data-test=module-detail]');
  await page.goto(`${sheetUrl}/edit`);
  await page.locator('[data-test=wizard-module]', { hasText: 'Fortuna' }).click({ timeout: 60000 });
  for (let guard = 0; guard < 10 && await page.locator('[data-test=wizard-step-abilities]').count() === 0; guard++) await next();
  await page.locator('[data-test=wizard-stat-6]').waitFor({ timeout: 15000 });
  const fortunaPool = (await page.locator('[data-test=wizard-pool-die]').allInnerTexts()).join(',');
  await page.locator('[data-test=wizard-pool-die]').first().click();
  await page.locator('[data-test=wizard-stat-6] [data-test=wizard-assign]').click();
  const fortunaWizard = (await page.locator('[data-test=wizard-stat-6]').innerText()).replace(/\s+/g, ' ').trim();
  await shot(page, 'module-wizard', '[data-test=wizard-stats]');
  for (let guard = 0; guard < 10 && await page.locator('[data-test=wizard-forge]').count() === 0; guard++) await next();
  await page.locator('[data-test=wizard-forge]').click();
  await page.locator('[data-test=character-sheet]').waitFor({ timeout: 30000 });
  await page.locator('[data-test=sheet-extra-ability]').waitFor({ timeout: 15000 });
  const fortunaSheet = (await page.locator('[data-test=sheet-extra-ability]').innerText()).replace(/\s+/g, ' ').trim();
  const sheetModules = (await page.locator('[data-test=sheet-modules]').innerText()).replace(/\s+/g, ' ').trim();
  await shot(page, 'module-sheet', '[data-test=sheet-scores]');
  results.push(`INFO modules: previews=${JSON.stringify(modulePreviews)} detail="${moduleEffects}" pool=${fortunaPool} wizard="${fortunaWizard}" sheet="${fortunaSheet}" modules="${sheetModules}"`);
  if (!/Fortuna \(FRT\)/.test(modulePreviews[0] ?? '') || !/Punti Fortuna, 3 usi/.test(modulePreviews[1] ?? '') || !/riposo lungo/.test(moduleEffects)
    || fortunaPool !== '10' || !/fortuna/i.test(fortunaWizard) || !/10/.test(fortunaWizard) || !/fortuna/i.test(fortunaSheet) || !/\+0/.test(fortunaSheet) || !/fortuna/i.test(sheetModules)) {
    throw new Error('unexpected rule module flow');
  }
  ok('rule modules: Fortuna written in the effects editor (ability + resource), picked in the wizard, joins the array as a seventh value and shows next to the six on the sheet');
  // The Wrapped: the year of the account, the rolls of this run counted; card by card to the persona
  // Hidden on the site for now (no links): its page opens only as a preview
  if (await page.locator('[data-test=home-wrapped], [data-test=account-wrapped]').count() !== 0) throw new Error('wrapped: a link is shown while it is hidden');
  // The year is asked for: in January the page opens on its own the one just ended, where this account has no rolls
  const wrappedYear = new Date().getFullYear();
  await page.goto(`${base}/wrapped?preview=true&year=${wrappedYear}`);
  await page.locator('[data-test=wrapped-stage][data-card=intro]').waitFor({ timeout: 30000 });
  await page.locator('[data-test=wrapped-next]').click();
  await page.locator('[data-test=wrapped-stage][data-card=dice]').waitFor({ timeout: 15000 });
  // The big number counts up from zero: the value it reaches is on the element
  const wrappedRolls = Number(await page.locator('[data-test=wrapped-big]').getAttribute('data-count'));
  // Playing: the bar of the card on show fills; paused again
  await page.locator('[data-test=wrapped-play]').click();
  const wrappedFilling = await page.locator('.rf-wrapped-bars i.fill').count();
  await page.locator('[data-test=wrapped-play]').click();
  for (let i = 0; i < 16 && (await page.locator('[data-test=wrapped-stage][data-card=persona]').count()) === 0; i++) await page.locator('[data-test=wrapped-next]').click();
  const persona = (await page.locator('[data-test=wrapped-big]').innerText()).trim();
  const wrappedGrid = await page.locator('.rf-wrapped-grid > div').count();
  // The title card as a 1080 px PNG
  const [wrappedDownload] = await Promise.all([page.waitForEvent('download', { timeout: 20000 }), page.locator('[data-test=wrapped-save]').click()]);
  const wrappedPng = readFileSync(await wrappedDownload.path());
  const wrappedPngWidth = wrappedPng.length > 24 && wrappedPng.toString('ascii', 1, 4) === 'PNG' ? wrappedPng.readUInt32BE(16) : 0;
  // The archive on the account page (in preview while hidden): this year, opened with a click
  await page.goto(`${base}/account?preview=true`);
  await page.locator(`[data-test=wrapped-archive-item][data-year="${wrappedYear}"]`).click({ timeout: 30000 });
  await page.locator('[data-test=wrapped-stage][data-card=intro]').waitFor({ timeout: 30000 });
  const wrappedOpenedYear = (await page.locator('[data-test=wrapped-big]').innerText()).trim();
  if (!(wrappedRolls > 0) || persona.length < 4 || wrappedFilling !== 1 || wrappedGrid < 2 || wrappedOpenedYear !== String(wrappedYear) || wrappedPngWidth !== 1080) {
    throw new Error(`wrapped: rolls=${wrappedRolls} persona="${persona}" filling=${wrappedFilling} grid=${wrappedGrid} archive opened ${wrappedOpenedYear} png=${wrappedPngWidth}`);
  }
  ok(`wrapped: ${wrappedRolls} rolls counted this year, played and paused, cards up to the title ("${persona}", ${wrappedGrid} numbers) saved as a 1080 px PNG, the archive of the account opens the year`);

  // The tutorial campaign: made from the list, opened with the guide (a lit step, the next one opens a tab), the
  // invites hidden, hidden from the list and brought back
  await page.goto(`${base}/campaigns`);
  await page.locator('[data-test=tutorial-start]').click();
  await page.locator('[data-test=tutorial-banner]').waitFor({ timeout: 30000 });
  const tutorialPath = new URL(page.url()).pathname;
  await page.locator('[data-test=tour-card]').waitFor({ timeout: 15000 });
  // Banner, header buttons, tabs, overview, clock: the sixth step opens the sessions
  for (let i = 0; i < 5; i++) await page.locator('[data-test=tour-next]').click();
  await page.locator('[data-test=campaign-tab-sessions].active').waitFor({ timeout: 15000 });
  const tourTitle = (await page.locator('[data-test=tour-title]').innerText()).trim();
  await page.locator('[data-test=session]').first().waitFor({ timeout: 15000 }).catch(() => {});
  const tutorialSessions = await page.locator('[data-test=session]').count();
  await page.locator('[data-test=tour-close]').click();
  await page.locator('[data-test=campaign-tab-members]').click();
  const tutorialInvites = await page.locator('[data-test=campaign-invite]').count();
  await page.locator('[data-test=campaign-tab-map]').click();
  await page.locator('[data-test=tutorial-hide]').click();
  await page.locator('[data-test=tutorial-show]').waitFor({ timeout: 30000 });
  const tutorialCards = await page.locator('[data-test=campaign-card-tutorial]').count();
  await page.locator('[data-test=tutorial-show]').click();
  await page.locator('[data-test=campaign-card-tutorial]').waitFor({ timeout: 15000 });
  if (tourTitle.toLowerCase() !== 'sessioni' || tutorialSessions !== 2 || tutorialInvites !== 0 || tutorialCards !== 0) {
    throw new Error(`tutorial: step "${tourTitle}" sessions=${tutorialSessions} invites=${tutorialInvites} cards when hidden=${tutorialCards}`);
  }
  ok('tutorial campaign: made for the account, the guide lights each tab, no invites, hidden from the list and shown again');

  // The guide walked to its end: the light never past the edges of the window (the tabs off screen on the right are
  // scrolled in before it moves), then on into the virtual tabletop, its steps opening the table's panels
  await page.goto(`${base}${tutorialPath}`);
  await page.locator('[data-test=tutorial-guide]').click();
  await page.locator('[data-test=tour-card]').waitFor({ timeout: 15000 });
  const spotOut = () => page.evaluate(() => {
    const spot = document.querySelector('.rf-tour-spot');
    if (!spot) return null;
    const r = spot.getBoundingClientRect();
    const out = r.left < -0.5 || r.top < -0.5 || r.right > document.documentElement.clientWidth + 0.5 || r.bottom > document.documentElement.clientHeight + 0.5;
    return out ? `${document.querySelector('[data-test=tour-title]')?.innerText}: ${Math.round(r.left)}..${Math.round(r.right)}` : null;
  });
  const tourOut = [];
  // The steps of the features added since (loot cards, the investigation board, sound scenes, typed pings, emotes,
  // Inspiration, traps, frames, shot preview, round effects, snapshots…): each must be shown, and lit (the target found)
  // once the step is ready. The titles are the Italian ones the run reads in
  const newSteps = new Set(['scene sonore automatiche', 'carte del bottino', 'lavagna delle indagini', 'il sipario sul nuovo luogo',
    'il telefono come controller', 'ping tipizzati', 'musica da combattimento', 'pulsante istantanea', 'istantanea della mappa',
    'emote: il pulsante', 'emote sul gettone', 'ispirazione: la moneta', 'ispirazione: regalarla', 'trappole: il pulsante', 'trappole: cosa fanno',
    'cornici: il pulsante', 'cornici dei trofei', 'anteprima di tiro', 'effetti a round: il pulsante', 'effetti a round', 'colpo di grazia e premi', 'evocazioni', 'la moneta dei rischi', 'avvisi a schermo']);
  const newSeen = new Map();
  // Every step lights its element (only the welcome at the table shows its card in the middle, with nothing to light),
  // and its card, however long the text, stays inside the window (the card scrolls)
  const unlit = [];
  const cardOut = [];
  const noteNewStep = async () => {
    await page.locator('[data-test=tour-next]:not([disabled]), [data-test=tour-finish]:not([disabled])').waitFor({ timeout: 20000 }).catch(() => {});
    const title = (await page.locator('[data-test=tour-title]').innerText()).trim().toLowerCase();
    if (title !== 'benvenuto al tavolo') {
      await page.locator('.rf-tour-spot').waitFor({ timeout: 8000 }).catch(() => {});
      const lit = await page.locator('.rf-tour-spot').count();
      if (newSteps.has(title)) newSeen.set(title, lit);
      else if (!lit) unlit.push(title);
    }
    const out = await page.evaluate(() => {
      const r = document.querySelector('[data-test=tour-card]')?.getBoundingClientRect();
      return !r || r.left < -0.5 || r.top < -0.5 || r.right > document.documentElement.clientWidth + 0.5 || r.bottom > document.documentElement.clientHeight + 0.5;
    });
    if (out) cardOut.push(title);
    if (await page.evaluate(() => /\*\*|`/.test(document.querySelector('[data-test=tour-card]')?.innerText ?? ''))) cardOut.push(`${title} (formatting marks shown)`);
  };
  // The first step too, before the first Next
  await noteNewStep();
  for (let i = 0; i < 80 && !page.url().includes('/vtt'); i++) {
    await page.locator('[data-test=tour-next]').click();
    await page.waitForTimeout(300);
    await noteNewStep();
    const out = await spotOut();
    if (out) tourOut.push(out);
  }
  await page.locator('[data-test=vtt] [data-test=tour-card]').waitFor({ timeout: 30000 });
  const tableTourTitle = (await page.locator('[data-test=tour-title]').innerText()).trim();
  let tableDrawer = 0;
  let demoTokens = 0;
  for (let i = 0; i < 140 && await page.locator('[data-test=tour-next]').count(); i++) {
    await page.locator('[data-test=tour-next]').click();
    await page.waitForTimeout(300);
    await noteNewStep();
    tableDrawer = Math.max(tableDrawer, await page.locator('[data-test=vtt-drawer]').count());
    // The guide's demo hero and NPC on the map while it shows the table
    demoTokens = Math.max(demoTokens, await page.locator('[data-test=map-token]', { hasText: 'Brunilde' }).count()
      + await page.locator('[data-test=map-token]', { hasText: 'Mirela' }).count());
    const out = await spotOut();
    if (out) tourOut.push(out);
  }
  await page.locator('[data-test=tour-finish]').click();
  await page.locator('[data-test=tutorial-done]').waitFor({ timeout: 30000 });
  // Gone with the guide: the demo hero is not among the campaign's characters
  await page.locator('[data-test=campaign-tab-characters]').click();
  await page.waitForTimeout(500);
  const demoLeft = await page.getByText('Brunilde').count();
  const newMissing = [...newSteps].filter((t) => !newSeen.has(t));
  const newUnlit = [...newSeen].filter(([, lit]) => !lit).map(([t]) => t);
  if (tourOut.length || tableTourTitle.toLowerCase() !== 'benvenuto al tavolo' || tableDrawer < 1 || demoTokens < 2 || demoLeft || newMissing.length || newUnlit.length
    || unlit.length || cardOut.length) {
    throw new Error(`tutorial guide: light off screen ${JSON.stringify(tourOut)} table step "${tableTourTitle}" drawer=${tableDrawer} demo tokens=${demoTokens} left=${demoLeft} missing steps=${JSON.stringify(newMissing)} steps with no target=${JSON.stringify(newUnlit)} unlit=${JSON.stringify(unlit)} card off screen=${JSON.stringify(cardOut)}`);
  }
  ok(`tutorial guide: every step lit (but the welcome at the table) with its card inside the window, the light never past the edges, on into the table with its panels and a demo hero and NPC, finished back on the campaign without them; the ${newSteps.size} steps of the newer features all there and lit`);

  // The tour of the whole site, started from the Home, signed in: every step finds its element across the pages, on the
  // desktop and on a phone upright and sideways, and the last button makes the tutorial campaign and opens its guide
  {
    const desk = await walkSiteTour(page);
    const keys = desk.seen.map((x) => x.path);
    if (desk.total < 25 || !['/search', '/dice', '/account', '/characters/new', '/homebrew', '/campaigns'].every((p) => keys.includes(p))) {
      throw new Error(`site tour (signed in): ${desk.total} steps through ${[...new Set(keys)].join(' ')}`);
    }
    if (desk.problems.length) throw new Error(`site tour (signed in, desktop): ${desk.problems.join(' | ').slice(0, 600)}`);
    await page.locator('[data-test=tour-final]').click();
    await page.locator('[data-test=tutorial-banner]').waitFor({ timeout: 30000 });
    await page.locator('[data-test=tour-card]').waitFor({ timeout: 15000 });
    if (!page.url().includes('tour=1')) throw new Error(`site tour: the final button went to ${page.url()}`);
    await page.locator('[data-test=tour-close]').click();
    for (const [name, viewport] of [['upright', { width: 390, height: 844 }], ['sideways', { width: 844, height: 390 }]]) {
      const phoneTour = await browser.newContext({ storageState: await context.storageState(), viewport, isMobile: true, hasTouch: true });
      const mobileTour = await phoneTour.newPage();
      const walk = await walkSiteTour(mobileTour);
      await phoneTour.close();
      if (walk.problems.length) throw new Error(`site tour (signed in, phone ${name}): ${walk.problems.join(' | ').slice(0, 600)}`);
      if (walk.total !== desk.total) throw new Error(`site tour (phone ${name}): ${walk.total} steps against ${desk.total}`);
    }
    ok(`site tour (signed in): ${desk.total} steps from the Home through search, dice, compendium, Homebrew, characters, account and campaigns, lit inside the window on desktop and on a 390x844 and 844x390 phone, the last button starts the tutorial campaign guide`);
  }


  // A Homebrew random table: three results numbered automatically (1d3), saved, opened and rolled
  await page.goto(`${base}/tables`);
  await page.locator('[data-test=table-add]').click();
  await page.locator('[data-test=table-editor]').waitFor({ timeout: 30000 });
  await page.locator('[data-test=table-name-it]').fill('Porte misteriose');
  const tableRows = page.locator('[data-test=table-editor-row]');
  while ((await tableRows.count()) > 3) await tableRows.last().locator('button').click();
  for (let i = 0; i < 3; i++) {
    await tableRows.nth(i).locator('[data-test=table-row-it]').fill(`Porta numero ${i + 1}, dietro ci sono [[1d4]] ratti`);
    await tableRows.nth(i).locator('[data-test=table-row-it]').press('Tab');
  }
  await page.locator('[data-test=table-spread]').click();
  if ((await page.locator('[data-test=table-dice]').inputValue()) !== '1d3') throw new Error('automatic numbering did not pick 1d3');
  await page.locator('[data-test=table-save]').click();
  await page.locator('[data-test=table-detail]').waitFor({ timeout: 15000 });
  await page.locator('[data-test=table-roll-go]').click();
  const homebrewRoll = (await page.locator('[data-test=table-roll-text]').innerText({ timeout: 15000 })).trim();
  if (!/^Porta numero [123], dietro ci sono [1-4] ratti$/.test(homebrewRoll)) throw new Error(`Homebrew table roll: "${homebrewRoll}"`);
  ok('random tables: a Homebrew table written, numbered automatically (1d3), saved and rolled with the dice in its text');
  await page.goto(`${base}/backgrounds`);
  await page.getByText('Accolito').first().waitFor({ timeout: 30000 });

  await page.reload();
  await page.getByText(email).first().waitFor({ timeout: 60000 });
  ok('session survives a page reload');

  await page.locator('[data-test=account-area]').getByRole('button', { name: 'Esci' }).click();
  await page.getByText('Accedi per forgiare').first().waitFor({ timeout: 30000 });
  await page.locator('[data-test=account-area]', { hasText: 'Accedi' }).waitFor({ timeout: 15000 });
  ok('logout from the sidebar restores the anonymous view');

  // Password recovery: "Password dimenticata?" on the sign-in form -> e-mail with a link to /reset-password -> new password signs in
  await page.goto(`${base}/reset-password`);
  await page.locator('[data-test=reset-password-invalid]').waitFor({ timeout: 30000 });
  await page.goto(`${base}/account`);
  const linkColor = await page.locator('[data-test=forgot-password-link]').evaluate(el => getComputedStyle(el).color);
  if (linkColor !== 'rgb(255, 140, 0)') throw new Error(`links should use the forge orange, "Password dimenticata?" is ${linkColor}`);
  ok('links use the forge orange instead of the Bootstrap blue');
  await page.locator('[data-test=forgot-password-link]').click();
  await page.locator('[data-test=forgot-email]').fill(email);
  await page.locator('[data-test=forgot-submit]').click();
  await page.locator('[data-test=forgot-password-sent]').waitFor({ timeout: 15000 });
  let resetLink;
  for (let i = 0; i < 20 && !resetLink; i++) {
    resetLink = readFileSync('../../api.log', 'utf8').match(new RegExp(`Reset your password for ${email.replace(/[.]/g, '\\.')}: (\\S+)`))?.[1];
    if (!resetLink) await page.waitForTimeout(500);
  }
  if (!resetLink || !resetLink.startsWith(`${base}/reset-password?email=`)) throw new Error(`reset link not found or not pointing to the client: ${resetLink}`);
  const resetCredential = ['Rf', crypto.randomUUID(), 'C!'].join('-');
  await page.goto(resetLink);
  await page.locator('[data-test=reset-new]').fill(resetCredential);
  await page.locator('[data-test=reset-repeat]').fill(`${resetCredential}x`);
  await page.locator('[data-test=reset-submit]').click();
  await page.getByText('Le due nuove password non coincidono.').waitFor({ timeout: 15000 });
  await page.locator('[data-test=reset-repeat]').fill(resetCredential);
  await page.locator('[data-test=reset-submit]').click();
  await page.locator('[data-test=reset-password-done]').waitFor({ timeout: 15000 });
  await page.goto(`${base}/account`);
  // Enter: with a field still empty it moves there, with both filled it signs in
  await page.locator('input[type=password]').fill(resetCredential);
  await page.locator('input[type=password]').press('Enter');
  await page.waitForTimeout(300);
  const enterFocus = await page.evaluate(() => document.activeElement?.getAttribute('type'));
  await page.keyboard.type(email);
  await page.keyboard.press('Enter');
  await page.locator('[data-test=account-area]', { hasText: email }).waitFor({ timeout: 30000 });
  if (enterFocus !== 'email') throw new Error(`Enter with the e-mail empty did not move to it: ${enterFocus}`);
  await page.locator('[data-test=account-area]').getByRole('button', { name: 'Esci' }).click();
  await page.locator('[data-test=account-area]', { hasText: 'Accedi' }).waitFor({ timeout: 15000 });
  ok('password recovery: link on the sign-in form, e-mail link to /reset-password, mismatch rejected, new password signs in with Enter (the first Enter moving to the empty e-mail field)');
  //	The pages of the characters at phone width, audited along the way (the compendium part audits the others)
  const wideCharacters = characterAudits.filter(Boolean);
  if (SHARD === 'play' && wideCharacters.length) throw new Error(`content wider than a 375 px phone: ${wideCharacters.join(' | ').slice(0, 300)}`);
  }

  // ===== Part "compendium" again: the language and the visitor's pages at phone width =====
  if (part('compendium')) {
  await page.goto(`${base}/backgrounds`);
  await page.getByText('Accedi per forgiare').first().waitFor({ timeout: 30000 });

  await page.locator('[data-test=lang-select] button').click();
  const languages = (await page.locator('[data-test=lang-select] [role=option]').allInnerTexts()).map((t) => t.trim());
  if (languages.join(',') !== 'English,Italiano') throw new Error(`unexpected language options: ${languages.join(',')}`);
  await page.locator('[data-test=lang-select] [role=option]', { hasText: 'English' }).click();
  await page.getByText('Sign in to forge').first().waitFor({ timeout: 15000 });
  await page.reload();
  await page.getByText('Sign in to forge').first().waitFor({ timeout: 60000 });
  const htmlLang = await page.evaluate(() => document.documentElement.lang);
  if (htmlLang !== 'en') throw new Error(`html lang is '${htmlLang}' after reload`);
  ok('language drop-down (English, Italiano): EN survives a reload and sets <html lang="en">');

  // Phone layout (375 px): no page or detail may be wider than the screen. Wide tables may scroll inside their own box,
  // anything else that sticks out of the window is reported with its class
  const phone = await browser.newContext({ viewport: { width: 375, height: 812 }, isMobile: true, hasTouch: true });
  const mobile = await phone.newPage();
  const overflow = (label) => overflowOf(mobile, label);
  const audits = [];
  const audit = async (path, ready, open) => {
    await mobile.goto(`${base}${path}`);
    await mobile.locator(ready).first().waitFor({ timeout: 60000 });
    await mobile.waitForTimeout(800);
    const expand = mobile.locator('[data-test$=expand-all]');
    if (await expand.count()) await expand.first().click();
    audits.push(await overflow(path));
    if (open) {
      await open();
      await mobile.locator('.rf-modal-dialog, .rf-info-modal').first().waitFor({ timeout: 15000 });
      await mobile.waitForTimeout(500);
      audits.push(await overflow(`${path} detail`));
    }
  };
  await audit('/', '[data-test=home-intro]');
  await audit('/rules', '[data-test=rules-group]', () => mobile.locator('[data-test=rules-tile]').first().click());
  await audit('/species', '.rf-card', () => mobile.locator('.rf-card').first().click());
  await audit('/backgrounds', '.rf-card', () => mobile.locator('.rf-card').first().click());
  await audit('/feats', '[data-test=feat-group]', () => mobile.locator('.rf-card').first().click());
  await audit('/spells', '[data-test=spell-level-group]', () => mobile.locator('[data-test=spell-card]').first().click());
  await audit('/classes', '[data-test=class-card]', () => mobile.locator('[data-test=class-card]').first().click());
  await audit('/equipment', '[data-test=equipment-group]', () => mobile.locator('[data-test=equipment-row]').first().click());
  await audit('/account', 'input[type=email]');

  // The same tour as a visitor: the public pages, a short note with a sign-in hint in place of the ones that need an
  // account, no broken step; the last button leads to the sign-in
  {
    const sizes = [['desktop', { width: 1280, height: 800 }, false], ['phone upright', { width: 390, height: 844 }, true], ['phone sideways', { width: 844, height: 390 }, true]];
    let visitorSteps = 0;
    for (const [name, viewport, mobileDevice] of sizes) {
      const visitor = await browser.newContext({ viewport, isMobile: mobileDevice, hasTouch: mobileDevice });
      const visitorPage = await visitor.newPage();
      const walk = await walkSiteTour(visitorPage);
      const paths = walk.seen.map((x) => x.path);
      if (walk.problems.length) throw new Error(`site tour (visitor, ${name}): ${walk.problems.join(' | ').slice(0, 600)}`);
      if (walk.total < 14 || paths.includes('/characters/new') || paths.includes('/homebrew') || !paths.includes('/dice') || !paths.includes('/spells')) {
        throw new Error(`site tour (visitor, ${name}): ${walk.total} steps through ${[...new Set(paths)].join(' ')}`);
      }
      visitorSteps = walk.total;
      if (name === 'desktop') {
        await visitorPage.locator('[data-test=tour-final]').click();
        await visitorPage.waitForURL('**/try', { timeout: 15000 });
        await visitorPage.locator('[data-test=guest-start]').waitFor({ timeout: 15000 });
        if (await visitorPage.locator('[data-test=tour-card]').count()) throw new Error('site tour (visitor): the guide stayed open after the last button');
      }
      await visitor.close();
    }
    ok(`site tour (visitor): ${visitorSteps} public steps with sign-in notes in place of the account pages, on desktop and on a 390x844 and 844x390 phone, the last button leads to the trial without an account`);
  }
  await phone.close();
  const wide = [...characterAudits, ...audits].filter(Boolean);
  results.push(`INFO phone layout: ${wide.length ? wide.join(' | ') : 'every page and detail fits 375 px'}`);
  if (wide.length) throw new Error(`content wider than a 375 px phone: ${wide.join(' | ').slice(0, 300)}`);
  ok('phone layout: dashboard, characters (list, every wizard step, sheet), glossary, species, backgrounds, feats, spells, classes, equipment and account (with their details) fit a 375 px screen');
  }
} catch (e) {
  results.push(`FAIL ${e.message.split('\n').filter(Boolean).slice(0, 8).join(' | ').slice(0, 1500)}`);
  const lastOk = results.filter((r) => r.startsWith('OK')).at(-1) ?? '';
  const where = await page.evaluate(() => `${location.pathname}${location.search} step="${document.querySelector('[data-test=wizard-step-title]')?.textContent?.trim() ?? ''}" problems="${document.querySelector('[data-test=wizard-error]')?.textContent?.replace(/\s+/g, ' ').trim() ?? ''}"`).catch(() => 'n/a');
  results.push(`DEBUG after "${lastOk.slice(3, 120)}" at ${where}`);
  results.push(`DEBUG last console messages: ${consoleErrors.slice(-4).map((c) => c.replace(/\s+/g, ' ').slice(0, 400)).join(' || ')}`);
  const stored = await page.evaluate(() => localStorage.getItem('realmforge.auth')).catch(() => 'n/a');
  results.push(`DEBUG localStorage=${stored ? stored.slice(0, 60) : stored}`);
  results.push(`DEBUG auth calls: ${authCalls.join(' | ')}`);
  const waiting = [...pending].map(([r, at]) => `${r.method()} ${new URL(r.url()).pathname} (${Math.round((Date.now() - at) / 1000)} s)`);
  results.push(`DEBUG API calls still waiting: ${waiting.slice(-8).join(' | ') || 'none'}`);
  results.push(`DEBUG last requests: ${lastRequests(25)}`);
  await page.screenshot({ path: 'ui-failure.png', fullPage: true });
  await page.screenshot({ path: 'shots/ui-failure.png', fullPage: true }).catch(() => { });
} finally {
  // GitHub shows at most 10 annotations per step: one line per result in the log, one summary annotation
  for (const r of results) console.log(r);
  const slowest = [...durations].sort((a, b) => b[0] - a[0]).slice(0, 15).map(([ms, name]) => `${(ms / 1000).toFixed(1)}s ${name.slice(0, 70)}`);
  console.log(`::notice title=ui-timing::total ${((Date.now() - started) / 1000).toFixed(0)}s — slowest: ${slowest.join(' | ')}`);
  console.log(`::notice title=ui::${results.filter((r) => r.startsWith('OK')).length} checks passed — ${results.join(' · ')}`);
  for (const r of results.filter((r) => r.startsWith('INFO phone'))) console.log(`::notice title=phone::${r.slice(0, 4000)}`);
  for (const r of results.filter((r) => r.startsWith('INFO character'))) console.log(`::notice title=character::${r.slice(0, 2000)}`);
  for (const r of results.filter((r) => r.startsWith('FAIL') || r.startsWith('DEBUG'))) console.log(`::error title=ui-fail::${r.slice(0, 2000)}`);
  for (const r of results.filter((r) => r.startsWith('WARN'))) console.log(`::warning title=ui-slow::${r.slice(0, 3000)}`);
  for (const c of consoleErrors.slice(0, 5)) console.log(`::warning title=ui-console::${c.slice(0, 200)}`);
  // The refusals the checks ask for on purpose (wrong password, an admin page for a player, sharing with nobody) are
  // logged; anything else that failed is a warning
  const expected = /^(400 DELETE \/api\/account|400 POST \/api\/auth\/manage\/info|403 GET \/api\/admin\/stats|404 POST \/api\/characters\/\{id\}\/shares)$/;
  for (const [key, count] of failedResponses) {
    console.log(expected.test(key) ? `expected refusal: ${key} ×${count}` : `::warning title=ui-failed-response::${key} ×${count}`);
  }
  await browser.close();
  if (results.some((r) => r.startsWith('FAIL'))) process.exit(1);
}
