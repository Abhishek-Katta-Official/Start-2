import type { useReviewQueue } from '../hooks/useReviewQueue';

export interface ReviewQueueListProps {
  review: ReturnType<typeof useReviewQueue>;
}
