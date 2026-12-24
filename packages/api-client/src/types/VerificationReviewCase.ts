import type { VerificationEvidence } from './VerificationEvidence';
import type { VerificationQueueItem } from './VerificationQueueItem';
import type { VerificationReason } from './VerificationReason';
import type { VerificationReview } from './VerificationReview';

export interface VerificationReviewCase {
  case: VerificationQueueItem;
  scopeStatement: string;
  acceptedEvidence: string[];
  evidence: VerificationEvidence[];
  reviews: VerificationReview[];
  appealDescription: string | null;
  reasons: VerificationReason[];
  isAssignedToMe: boolean;
  openedEvidenceIds: string[];
}
