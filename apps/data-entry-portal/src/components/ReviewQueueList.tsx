import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { Notice, countLabel, describeError } from '@matrimony/ui';
import { useRejection } from '../hooks/useRejection';
import type { ReviewQueueListProps } from '../types/ReviewQueueListProps';
import { RejectionForm } from './RejectionForm';
import { ReviewCard } from './ReviewCard';

export function ReviewQueueList({ review }: ReviewQueueListProps) {
  const rejection = useRejection();
  const error = describeError(review.queue.error ?? review.approve.error ?? review.reject.error);
  return review.queue.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : (
    <>
      {error && <Notice tone="danger" title={error} />}
      <Notice tone="info" title={countLabel(review.queue.data?.length ?? 0, 'profile waiting', 'profiles waiting')} message="Check entered data against documents, correct it in the member record if needed, then approve or reject with a reason." />
      {review.queue.data?.map((card) => (
        <ReviewCard key={card.id} card={card} onApprove={() => review.approve.mutate(card.id)} onReject={() => rejection.begin(card.id)} />
      ))}
      {rejection.rejectingId && (
        <RejectionForm rejection={rejection} onSubmit={() => review.reject.mutate({ id: rejection.rejectingId!, reason: rejection.reason }, { onSuccess: rejection.cancel })} />
      )}
    </>
  );
}
