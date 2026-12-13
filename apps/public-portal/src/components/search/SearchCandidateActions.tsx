import { router } from 'expo-router';
import { PremiumButton } from '@matrimony/ui';
import { useEngagement } from '../../hooks/useEngagement';
import type { SearchCandidateActionsProps } from '../../types/SearchCandidateActionsProps';
import { EngagementButtons } from '../engagement/EngagementButtons';
import { EngagementPanel } from '../engagement/EngagementPanel';

export function SearchCandidateActions({ candidate }: SearchCandidateActionsProps) {
  const engagement = useEngagement(candidate.candidateUserId);
  const profileId = candidate.profileId;
  return (
    <>
      <EngagementButtons engagement={engagement} personName={candidate.displayName} />
      {profileId && <PremiumButton label="View profile" accessibilityLabel={`View profile of ${candidate.displayName}`} variant="ghost" onPress={() => router.navigate({ pathname: '/profile-view/[profileId]', params: { profileId } })} />}
      <EngagementPanel engagement={engagement} />
    </>
  );
}
