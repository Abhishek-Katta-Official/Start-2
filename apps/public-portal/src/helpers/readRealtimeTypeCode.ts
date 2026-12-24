import type { RealtimeEnvelope } from '@matrimony/api-client';

export function readRealtimeTypeCode(envelope: RealtimeEnvelope): string {
  const value = envelope.payload.typeCode;
  return typeof value === 'string' ? value : '';
}
