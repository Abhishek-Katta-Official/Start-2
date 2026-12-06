export interface TenantProvisioning {
  id: string;
  jobType: string;
  status: string;
  currentStep: string;
  completedSteps: string[];
  remainingSteps: string[];
  retryCount: number;
  lastErrorCode: string | null;
  defaultBranchId: string | null;
  ownerInvitationId: string | null;
  startedOn: string;
  completedOn: string | null;
}
