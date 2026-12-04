import type { Interest } from './Interest';
import type { InterestConnection } from './InterestConnection';
import type { InterestSummary } from './InterestSummary';

export interface InterestInbox {
  received: Interest[];
  sent: Interest[];
  connections: InterestConnection[];
  summary: InterestSummary;
  sentToday: number;
  dailyLimit: number;
  hasPaidPlan: boolean;
}
