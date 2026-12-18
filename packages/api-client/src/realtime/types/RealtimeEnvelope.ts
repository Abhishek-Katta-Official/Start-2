export interface RealtimeEnvelope {
  topic: string;
  payload: Record<string, unknown>;
  occurredOn: string;
}
