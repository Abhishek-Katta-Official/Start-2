import type { Session } from '../types/Session';
import { refreshTokenStorage } from './refreshTokenStorage';

const legacyStorageKey = 'matrimony.session';
const listeners = new Set<() => void>();
const notify = () => listeners.forEach((listener) => listener());

let current: Session | null = null;
let isRestoring = true;

try {
  globalThis.localStorage?.removeItem(legacyStorageKey);
} catch {
  isRestoring = true;
}

export const sessionStore = {
  read: (): Session | null => current,
  readIsRestoring: (): boolean => isRestoring,
  save: (session: Session) => {
    current = session;
    void refreshTokenStorage.write(session.refreshToken ?? null).catch(() => undefined);
    notify();
  },
  clear: () => {
    current = null;
    void refreshTokenStorage.write(null).catch(() => undefined);
    notify();
  },
  markRestored: () => {
    isRestoring = false;
    notify();
  },
  subscribe: (listener: () => void) => {
    listeners.add(listener);
    return () => {
      listeners.delete(listener);
    };
  },
};
