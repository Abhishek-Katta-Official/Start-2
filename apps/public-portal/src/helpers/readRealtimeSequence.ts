import type { RealtimeEnvelope } from '@matrimony/api-client';

export function readRealtimeSequence(envelope: RealtimeEnvelope): number {
  const value = envelope.payload.sequence;
  return typeof value === 'number' ? value : Number.MAX_SAFE_INTEGER;
}
