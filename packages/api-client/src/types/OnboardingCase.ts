import type { OnboardingStep } from './OnboardingStep';

export interface OnboardingCase {
  id: string;
  memberUserId: string;
  channel: string;
  status: string;
  workflowVersion: string;
  progressPercent: number;
  completedRequiredSteps: number;
  requiredSteps: number;
  assignedToUserId: string | null;
  tenantId: string | null;
  branchId: string | null;
  startedOn: string;
  lastEvaluatedOn: string | null;
  publishedOn: string | null;
  steps: OnboardingStep[];
  openIssues: { stepCode: string; message: string; raisedOn: string }[];
  transitions: { fromStatus: string; toStatus: string; reason: string | null; actorUserId: string | null; occurredOn: string }[];
}
