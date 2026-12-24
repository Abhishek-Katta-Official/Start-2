import { useEffect, useState } from 'react';
import { useRealtimeStatus } from '@matrimony/api-client';

const graceMilliseconds = 3_000;

export function useLiveUpdatesPaused(): boolean {
  const isConnected = useRealtimeStatus() === 'connected';
  const [isPaused, setIsPaused] = useState(false);
  useEffect(() => {
    const timer = setTimeout(() => setIsPaused(!isConnected), isConnected ? 0 : graceMilliseconds);
    return () => clearTimeout(timer);
  }, [isConnected]);
  return isPaused;
}
