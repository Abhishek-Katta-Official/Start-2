export interface OnboardingCaseSummary {
  memberUserId: string;
  channel: string;
  status: string;
  progressPercent: number;
  nextStep: string | null;
  assignedToUserId: string | null;
  branchId: string | null;
  startedOn: string;
  lastEvaluatedOn: string | null;
}
