export interface InterestSummary {
  receivedAwaiting: number;
  sentAwaiting: number;
  accepted: number;
  activeConnections: number;
  sentToday: number;
  dailyLimit: number;
  hasPaidPlan: boolean;
}
