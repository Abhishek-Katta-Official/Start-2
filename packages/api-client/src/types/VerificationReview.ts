export interface VerificationReview {
  stage: string;
  decision: string;
  reasonCode: string | null;
  reasonMessage: string | null;
  restrictedNotes: string | null;
  reviewerName: string | null;
  reviewedOn: string;
}
