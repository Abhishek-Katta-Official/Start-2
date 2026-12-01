import type { Interest } from './Interest';

export interface InterestInbox {
  received: Interest[];
  sent: Interest[];
  sentToday: number;
  dailyLimit: number;
  hasPaidPlan: boolean;
}
