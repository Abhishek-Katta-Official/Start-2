import { router } from 'expo-router';
import { PremiumButton } from '@matrimony/ui';
import { useEngagement } from '../../hooks/useEngagement';
import type { SearchCandidateActionsProps } from '../../types/SearchCandidateActionsProps';
import { EngagementButtons } from '../engagement/EngagementButtons';
import { EngagementPanel } from '../engagement/EngagementPanel';
import { describeCandidate } from '../../helpers/describeCandidate';

export function SearchCandidateActions({ candidate }: SearchCandidateActionsProps) {
  const engagement = useEngagement(candidate.candidateUserId);
  const profileId = candidate.profileId;
  const personName = describeCandidate(candidate);
  return (
    <>
      <EngagementButtons engagement={engagement} personName={personName} />
      {profileId && <PremiumButton label="View profile" accessibilityLabel={`View profile of ${personName}`} variant="ghost" onPress={() => router.navigate({ pathname: '/profile-view/[profileId]', params: { profileId } })} />}
      <EngagementPanel engagement={engagement} />
    </>
  );
}
