import { apiUrl } from '../apiUrl';
import { platformHeaders } from '../request/platformHeaders';
import type { Session } from '../types/Session';
import { refreshTokenStorage } from './refreshTokenStorage';
import { sessionStore } from './sessionStore';

let inFlight: Promise<Session | null> | null = null;

const rejectedStatuses = new Set([400, 401, 403]);

const keepOrClear = async (response: Response): Promise<Session | null> => {
  const session = response.ok ? ((await response.json()) as Session) : null;
  if (session) sessionStore.save(session);
  else if (rejectedStatuses.has(response.status)) sessionStore.clear();
  return session;
};

const performRefresh = async (): Promise<Session | null> => {
  const refreshToken = await refreshTokenStorage.read().catch(() => null);
  const response = await fetch(apiUrl('identity/refresh'), {
    method: 'POST',
    credentials: 'include',
    headers: { 'Content-Type': 'application/json', Accept: 'application/json', ...platformHeaders() },
    body: JSON.stringify({ refreshToken }),
  }).catch(() => null);
  return response ? keepOrClear(response) : null;
};

export const refreshSession = (): Promise<Session | null> => {
  inFlight ??= performRefresh().finally(() => {
    inFlight = null;
  });
  return inFlight;
};

export const restoreSession = () => refreshSession().finally(sessionStore.markRestored);
