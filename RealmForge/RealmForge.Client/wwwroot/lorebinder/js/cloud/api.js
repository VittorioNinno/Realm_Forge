/*
 * The link to RealmForge: the address of the API (the one the app uses, from its settings) and the session of the
 * account open in the app (the same tokens, in localStorage). An expired token is renewed once and the call retried.
 */
const AUTH_KEY = 'realmforge.auth';

let basePromise = null;

/** Address of the API, with the trailing slash. */
export function apiBase() {
  basePromise ??= (async () => {
    for (const file of ['/appsettings.json', '/appsettings.Development.json']) {
      try {
        const response = await fetch(file, { cache: 'no-store' });
        if (!response.ok) continue;
        const settings = await response.json();
        if (settings?.ApiBaseUrl) return settings.ApiBaseUrl.replace(/\/?$/, '/');
      } catch { /* not JSON (the app's page in its place): the next one is tried */ }
    }
    return `${location.origin}/`;
  })();
  return basePromise;
}

function readTokens() {
  try { return JSON.parse(localStorage.getItem(AUTH_KEY) || 'null'); } catch { return null; }
}

/** A RealmForge session is open in this browser. */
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
    try { localStorage.setItem(AUTH_KEY, JSON.stringify(renewed)); } catch { /* it stays valid for this page */ }
    return renewed;
  } catch { return null; }
}

/** A call to the API with the account's session; returns the Response. */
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
