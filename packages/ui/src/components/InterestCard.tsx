import { describeInterestBadges, describeInterestMeta, describeInterestNote } from '../formatting/describeInterest';
import { listInterestActions } from '../formatting/listInterestActions';
import type { InterestCardProps } from '../types/InterestCardProps';
import { PremiumButton } from './PremiumButton';
import { ProfileSummaryCard } from './ProfileSummaryCard';

export function InterestCard({ interest, onAct }: InterestCardProps) {
  return (
    <ProfileSummaryCard
      name={interest.otherDisplayName}
      initials={interest.otherInitials}
      meta={describeInterestMeta(interest)}
      matchLabel={describeInterestNote(interest)}
      badges={describeInterestBadges(interest)}
    >
      {listInterestActions(interest).map((option) => (
        <PremiumButton key={option.action} label={option.label} variant={option.variant} onPress={() => onAct(interest.id, option.action)} />
      ))}
    </ProfileSummaryCard>
  );
}
