import { useSyncExternalStore } from 'react';
import { realtimeStatusStore } from './realtimeStatusStore';

export function useRealtimeStatus() {
  return useSyncExternalStore(realtimeStatusStore.subscribe, realtimeStatusStore.read, realtimeStatusStore.read);
}
