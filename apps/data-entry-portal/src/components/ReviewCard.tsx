import { PremiumButton, ProfileSummaryCard } from '@matrimony/ui';
import { describeProfileMeta } from '../helpers/describeProfileMeta';
import type { ReviewCardProps } from '../types/ReviewCardProps';

export function ReviewCard({ card, onApprove, onReject }: ReviewCardProps) {
  const submitted = card.submittedOn ? new Date(card.submittedOn).toLocaleString() : '';
  return (
    <ProfileSummaryCard name={card.displayName} initials={card.initials} meta={describeProfileMeta(card)} matchLabel={`Submitted ${submitted} · ${card.completionPercent}% complete`} badges={[card.status]}>
      <PremiumButton label="Approve" onPress={onApprove} />
      <PremiumButton label="Reject" variant="secondary" onPress={onReject} />
    </ProfileSummaryCard>
  );
}
