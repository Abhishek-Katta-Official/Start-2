import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { Notice, ScreenContainer, countLabel, describeError } from '@matrimony/ui';
import { RejectionForm } from '../components/RejectionForm';
import { RequireStaff } from '../components/RequireStaff';
import { ReviewCard } from '../components/ReviewCard';
import { useRejection } from '../hooks/useRejection';
import { useReviewQueue } from '../hooks/useReviewQueue';

function VerificationQueue() {
  const review = useReviewQueue();
  const rejection = useRejection();
  const error = describeError(review.queue.error ?? review.approve.error ?? review.reject.error);
  return review.queue.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : (
    <>
      {error && <Notice tone="danger" title={error} />}
      <Notice tone="info" title={countLabel(review.queue.data?.length ?? 0, 'profile waiting', 'profiles waiting')} message="Approve to publish a profile, or reject with a reason the member will see." />
      {review.queue.data?.map((card) => (
        <ReviewCard key={card.id} card={card} onApprove={() => review.approve.mutate(card.id)} onReject={() => rejection.begin(card.id)} />
      ))}
      {rejection.rejectingId && (
        <RejectionForm rejection={rejection} onSubmit={() => review.reject.mutate({ id: rejection.rejectingId!, reason: rejection.reason }, { onSuccess: rejection.cancel })} />
      )}
    </>
  );
}

export default function VerificationScreen() {
  return (
    <ScreenContainer overline="Phase 1 · Verification" title="Verification queue" subtitle="Profiles submitted by members, oldest first.">
      <RequireStaff>
        <VerificationQueue />
      </RequireStaff>
    </ScreenContainer>
  );
}
