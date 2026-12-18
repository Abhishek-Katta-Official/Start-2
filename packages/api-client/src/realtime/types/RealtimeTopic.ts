import type { realtimeTopics } from '../realtimeTopics';

export type RealtimeTopic = (typeof realtimeTopics)[keyof typeof realtimeTopics];
