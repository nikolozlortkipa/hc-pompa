export const TOKEN_KEY = 'token';

/** Reads the JWT `exp` claim (seconds since epoch); null if the token can't be decoded. */
function tokenExpiry(token: string): number | null {
  try {
    const payload = token.split('.')[1];
    if (!payload) return null;
    const base64 = payload.replace(/-/g, '+').replace(/_/g, '/');
    const json = JSON.parse(atob(base64.padEnd(base64.length + (4 - base64.length % 4) % 4, '=')));
    return typeof json.exp === 'number' ? json.exp : null;
  } catch {
    return null;
  }
}

export function isTokenExpired(token: string): boolean {
  const exp = tokenExpiry(token);
  return exp === null || exp * 1000 <= Date.now();
}

/**
 * Returns the stored token if it is still valid. An expired or malformed token
 * is removed right away, so the app can log out without waiting on the backend
 * (which may be cold-starting) to answer with a 401.
 */
export function getValidToken(): string | null {
  const token = localStorage.getItem(TOKEN_KEY);
  if (!token) return null;
  if (isTokenExpired(token)) {
    localStorage.removeItem(TOKEN_KEY);
    return null;
  }
  return token;
}
