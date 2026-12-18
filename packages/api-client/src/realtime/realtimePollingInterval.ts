import type { RealtimeStatus } from './types/RealtimeStatus';

export function realtimePollingInterval(status: RealtimeStatus, intervalMilliseconds: number): number | false {
  return status === 'connected' ? false : intervalMilliseconds;
}
