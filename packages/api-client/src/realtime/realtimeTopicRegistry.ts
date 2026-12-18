import type { RealtimeEnvelope } from './types/RealtimeEnvelope';
import type { RealtimeHandler } from './types/RealtimeHandler';

const handlersByTopic = new Map<string, Set<RealtimeHandler>>();

const runSafely = (handler: RealtimeHandler, envelope: RealtimeEnvelope) => {
  try {
    handler(envelope);
  } catch {
    return;
  }
};

export const realtimeTopicRegistry = {
  subscribe: (topic: string, handler: RealtimeHandler) => {
    const handlers = handlersByTopic.get(topic) ?? new Set<RealtimeHandler>();
    handlersByTopic.set(topic, handlers.add(handler));
    return () => {
      handlers.delete(handler);
    };
  },
  dispatch: (envelope: RealtimeEnvelope) => {
    handlersByTopic.get(envelope.topic)?.forEach((handler) => runSafely(handler, envelope));
  },
};
