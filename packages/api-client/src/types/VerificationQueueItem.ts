import type { VerificationStatus } from './VerificationStatus';

export interface VerificationQueueItem {
  id: string;
  caseNumber: string;
  memberUserId: string;
  memberName: string;
  typeCode: string;
  title: string;
  claimValue: string;
  status: VerificationStatus;
  submittedOn: string | null;
  reviewerUserId: string | null;
  reviewerName: string | null;
}
