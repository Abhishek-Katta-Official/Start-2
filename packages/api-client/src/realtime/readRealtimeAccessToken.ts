import { refreshSession } from '../session/refreshSession';
import { sessionStore } from '../session/sessionStore';
import type { Session } from '../types/Session';

const expiryMarginMilliseconds = 30_000;

const isFresh = (session: Session | null): session is Session =>
  session !== null && Date.parse(session.expiresOn) - expiryMarginMilliseconds > Date.now();

export async function readRealtimeAccessToken(): Promise<string> {
  const current = sessionStore.read();
  const session = isFresh(current) ? current : await refreshSession();
  if (!session) throw new Error('No signed-in session for live updates.');
  return session.accessToken;
}
