import { useEffect, useRef } from 'react';
import { useRealtimeStatus } from '@matrimony/api-client';

export function useRealtimeConnected(onConnected: () => void) {
  const status = useRealtimeStatus();
  const previousStatus = useRef(status);
  const latestHandler = useRef(onConnected);
  latestHandler.current = onConnected;
  useEffect(() => {
    if (status === 'connected' && previousStatus.current !== 'connected') latestHandler.current();
    previousStatus.current = status;
  }, [status]);
}
