export interface InterestPolicySettings {
  allowSendInterest: boolean;
  allowIntroductoryMessage: boolean;
  introductoryMessageRequired: boolean;
  maximumMessageLength: number;
  maximumPendingOutgoing: number;
  maximumPendingIncoming: number;
  freeDailyRequests: number;
  paidDailyRequests: number;
  expirationDays: number;
  reminderDaysBeforeExpiry: number;
  allowReminders: boolean;
  maximumRemindersPerRequest: number;
  allowInformationRequest: boolean;
  maximumInformationRequests: number;
  allowReinterestAfterWithdrawal: boolean;
  allowReinterestAfterExpiry: boolean;
  reinterestCooldownDays: number;
  allowReinterestAfterDecline: boolean;
  requireSubscription: boolean;
  requireMatchmakerApproval: boolean;
  allowBulkInterest: boolean;
  replyNudgeThreshold: number;
  replyNudgeAfterDays: number;
}
