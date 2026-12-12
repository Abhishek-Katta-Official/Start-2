export interface InterestSummary {
  receivedAwaiting: number;
  sentAwaiting: number;
  accepted: number;
  activeConnections: number;
  sentToday: number;
  dailyLimit: number;
  hasPaidPlan: boolean;
  awaitingReplyCount: number;
  overdueReplyCount: number;
  isSendingPaused: boolean;
  replyNudgeThreshold: number;
  replyNudgeAfterDays: number;
}
