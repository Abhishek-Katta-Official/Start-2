import { useSyncExternalStore } from 'react';
import { sessionStore } from './sessionStore';

export function useSessionRestoring(): boolean {
  return useSyncExternalStore(sessionStore.subscribe, sessionStore.readIsRestoring, sessionStore.readIsRestoring);
}
