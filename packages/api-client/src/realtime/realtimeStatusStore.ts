import type { RealtimeStatus } from './types/RealtimeStatus';

const listeners = new Set<() => void>();
let current: RealtimeStatus = 'offline';

export const realtimeStatusStore = {
  read: (): RealtimeStatus => current,
  set: (status: RealtimeStatus) => {
    if (status === current) return;
    current = status;
    listeners.forEach((listener) => listener());
  },
  subscribe: (listener: () => void) => {
    listeners.add(listener);
    return () => {
      listeners.delete(listener);
    };
  },
};
