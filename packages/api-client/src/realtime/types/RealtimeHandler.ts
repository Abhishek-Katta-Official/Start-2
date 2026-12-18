import type { RealtimeEnvelope } from './RealtimeEnvelope';

export type RealtimeHandler = (envelope: RealtimeEnvelope) => void;
