import { PremiumButton, ProfileSummaryCard } from '@matrimony/ui';
import { useEngagement } from '../../hooks/useEngagement';
import { describeShortlistNote } from '../../mappers/interestInboxMapper';
import type { ShortlistCardProps } from '../../types/ShortlistCardProps';
import { EngagementButtons } from '../engagement/EngagementButtons';
import { EngagementPanel } from '../engagement/EngagementPanel';

export function ShortlistCard({ entry, onRemove }: ShortlistCardProps) {
  const engagement = useEngagement(entry.candidateUserId);
  return (
    <>
      <ProfileSummaryCard
        name={entry.displayName}
        initials={entry.initials}
        meta={[entry.age, entry.city, entry.religion, entry.highestEducation, entry.occupation].filter(Boolean).join(' · ')}
        matchLabel={describeShortlistNote(entry.note, entry.isAddedOnBehalf)}
        badges={['Verified']}
      >
        <EngagementButtons engagement={engagement} canShortlist={false} />
        <PremiumButton label="Remove" variant="ghost" onPress={() => onRemove(entry.candidateUserId)} />
      </ProfileSummaryCard>
      <EngagementPanel engagement={engagement} />
    </>
  );
}
