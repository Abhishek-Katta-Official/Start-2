import type { Session } from '../types/Session';

const storageKey = 'matrimony.session';
const listeners = new Set<() => void>();

function readStoredSession(): Session | null {
  try {
    const raw = globalThis.localStorage?.getItem(storageKey);
    if (!raw) {
      return null;
    }
    const session = JSON.parse(raw) as Session;
    return Date.parse(session.expiresOn) > Date.now() ? session : null;
  } catch {
    return null;
  }
}

function writeStoredSession(session: Session | null) {
  try {
    if (session) {
      globalThis.localStorage?.setItem(storageKey, JSON.stringify(session));
    } else {
      globalThis.localStorage?.removeItem(storageKey);
    }
  } catch {
    return;
  }
}

let current: Session | null = readStoredSession();

export const sessionStore = {
  read: (): Session | null => current,
  save: (session: Session) => {
    current = session;
    writeStoredSession(session);
    listeners.forEach((listener) => listener());
  },
  clear: () => {
    current = null;
    writeStoredSession(null);
    listeners.forEach((listener) => listener());
  },
  subscribe: (listener: () => void) => {
    listeners.add(listener);
    return () => {
      listeners.delete(listener);
    };
  },
};
