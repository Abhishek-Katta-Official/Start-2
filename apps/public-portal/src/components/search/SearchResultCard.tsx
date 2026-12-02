import { router } from 'expo-router';
import { PremiumButton, ProfileSummaryCard } from '@matrimony/ui';
import { describeProfileMeta } from '../../helpers/describeProfileMeta';
import { useEngagement } from '../../hooks/useEngagement';
import type { SearchResultCardProps } from '../../types/SearchResultCardProps';
import { EngagementButtons } from '../engagement/EngagementButtons';
import { EngagementPanel } from '../engagement/EngagementPanel';

export function SearchResultCard({ card }: SearchResultCardProps) {
  const engagement = useEngagement(card.ownerUserId);
  return (
    <>
      <ProfileSummaryCard name={card.displayName} initials={card.initials} meta={describeProfileMeta(card)} badges={['Verified']}>
        <EngagementButtons engagement={engagement} />
        <PremiumButton label="View profile" variant="ghost" onPress={() => router.navigate({ pathname: '/profile-view/[profileId]', params: { profileId: card.id } })} />
      </ProfileSummaryCard>
      <EngagementPanel engagement={engagement} />
    </>
  );
}
