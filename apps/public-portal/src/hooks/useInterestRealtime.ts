import { useState } from 'react';
import { realtimeTopics, useRealtimeTopic } from '@matrimony/api-client';
import { applyInterestAlert } from '../helpers/applyInterestAlert';
import { readRealtimeTypeCode } from '../helpers/readRealtimeTypeCode';
import { useInterestRefresh } from './useInterestRefresh';

export function useInterestRealtime() {
  const [hasNewInterest, setHasNewInterest] = useState(false);
  const refresh = useInterestRefresh();
  useRealtimeTopic(realtimeTopics.notificationCreated, (envelope) => applyInterestAlert(readRealtimeTypeCode(envelope), refresh, () => setHasNewInterest(true)));
  useRealtimeTopic(realtimeTopics.reconnected, refresh);
  return { hasNewInterest, dismissNewInterest: () => setHasNewInterest(false) };
}
