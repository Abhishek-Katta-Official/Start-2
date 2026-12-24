import type { VerificationAction } from './VerificationAction';
import type { VerificationEvidence } from './VerificationEvidence';
import type { VerificationStatus } from './VerificationStatus';

export interface VerificationCase {
  id: string;
  caseNumber: string;
  typeCode: string;
  title: string;
  claimValue: string;
  status: VerificationStatus;
  statusMessage: string | null;
  isCurrent: boolean;
  requestedOn: string;
  submittedOn: string | null;
  decidedOn: string | null;
  validUntil: string | null;
  evidence: VerificationEvidence[];
  availableActions: VerificationAction[];
}
