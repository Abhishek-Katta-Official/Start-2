import type { RealtimeEnvelope } from '@matrimony/api-client';

export function readRealtimeConversationId(envelope: RealtimeEnvelope): string | null {
  const value = envelope.payload.conversationId;
  return typeof value === 'string' ? value : null;
}
