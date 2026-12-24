import type { VerificationReviewCase } from '@matrimony/api-client';
import type { CheckReview } from './CheckReview';

export interface CheckReviewProps {
  file: VerificationReviewCase;
  review: CheckReview;
}
