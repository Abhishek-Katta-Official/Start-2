import { realtimePollingInterval } from './realtimePollingInterval';
import { useRealtimeStatus } from './useRealtimeStatus';

export function useRealtimeAwareInterval(intervalMilliseconds: number): number | false {
  const status = useRealtimeStatus();
  return realtimePollingInterval(status, intervalMilliseconds);
}
