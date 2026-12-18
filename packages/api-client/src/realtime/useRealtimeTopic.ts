import { useEffect, useRef } from 'react';
import { realtimeTopicRegistry } from './realtimeTopicRegistry';
import type { RealtimeHandler } from './types/RealtimeHandler';
import type { RealtimeTopic } from './types/RealtimeTopic';

export function useRealtimeTopic(topic: RealtimeTopic, handler: RealtimeHandler) {
  const latestHandler = useRef(handler);
  latestHandler.current = handler;
  useEffect(() => realtimeTopicRegistry.subscribe(topic, (envelope) => latestHandler.current(envelope)), [topic]);
}
