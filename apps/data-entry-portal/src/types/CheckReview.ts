import type { VerificationAuditEntry, VerificationDecisionRequest, VerificationReviewCase } from '@matrimony/api-client';

export interface CheckReview {
  file: VerificationReviewCase | undefined;
  audit: readonly VerificationAuditEntry[];
  isPending: boolean;
  isBusy: boolean;
  error: string | null;
  claim: () => void;
  openEvidence: (evidenceId: string) => void;
  decide: (request: VerificationDecisionRequest) => void;
}
