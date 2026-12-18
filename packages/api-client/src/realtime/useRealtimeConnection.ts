import { useEffect } from 'react';
import { useSession } from '../session/useSession';
import { realtimeClient } from './realtimeClient';

export function useRealtimeConnection() {
  const userId = useSession()?.user.userId ?? null;
  useEffect(() => {
    if (!userId) return undefined;
    realtimeClient.start();
    return realtimeClient.stop;
  }, [userId]);
}
