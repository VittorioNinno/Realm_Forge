/*
 * Collegamento a RealmForge: l'indirizzo delle API (lo stesso che usa l'app, dalle sue impostazioni) e la sessione
 * dell'account aperta nell'app (gli stessi token, in localStorage). Un token scaduto si rinnova una volta e si riprova.
 */
const AUTH_KEY = 'realmforge.auth';

let basePromise = null;

/** Indirizzo delle API, con la barra finale. */
export function apiBase() {
  basePromise ??= (async () => {
    for (const file of ['/appsettings.json', '/appsettings.Development.json']) {
      try {
        const response = await fetch(file, { cache: 'no-store' });
        if (!response.ok) continue;
        const settings = await response.json();
        if (settings?.ApiBaseUrl) return settings.ApiBaseUrl.replace(/\/?$/, '/');
      } catch { /* non è JSON (la pagina dell'app al suo posto): si prova il successivo */ }
    }
    return `${location.origin}/`;
  })();
  return basePromise;
}

function readTokens() {
  try { return JSON.parse(localStorage.getItem(AUTH_KEY) || 'null'); } catch { return null; }
}

/** C'è una sessione di RealmForge aperta in questo browser. */
export const signedIn = () => Boolean(readTokens()?.AccessToken);

async function refresh(base, tokens) {
  try {
    const response = await fetch(`${base}api/auth/refresh`, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify({ refreshToken: tokens.RefreshToken }),
    });
    if (!response.ok) return null;
    const body = await response.json();
    const renewed = {
      AccessToken: body.accessToken,
      RefreshToken: body.refreshToken,
      ExpiresAt: new Date(Date.now() + body.expiresIn * 1000).toISOString(),
    };
    try { localStorage.setItem(AUTH_KEY, JSON.stringify(renewed)); } catch { /* resta valido per questa pagina */ }
    return renewed;
  } catch { return null; }
}

/** Chiamata alle API con la sessione dell'account; restituisce la Response. */
export async function api(method, path, body) {
  const base = await apiBase();
  const send = (tokens) => fetch(`${base}${path}`, {
    method,
    headers: {
      ...(body !== undefined ? { 'Content-Type': 'application/json' } : {}),
      ...(tokens?.AccessToken ? { Authorization: `Bearer ${tokens.AccessToken}` } : {}),
    },
    body: body !== undefined ? JSON.stringify(body) : undefined,
  });
  const tokens = readTokens();
  let response = await send(tokens);
  if (response.status === 401 && tokens?.RefreshToken) {
    const renewed = await refresh(base, tokens);
    if (renewed) response = await send(renewed);
  }
  return response;
}
