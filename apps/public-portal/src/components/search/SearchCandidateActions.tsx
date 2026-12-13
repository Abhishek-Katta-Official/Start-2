import { OverflowMenu, PremiumButton } from '@matrimony/ui';
import { useEngagement } from '../../hooks/useEngagement';
import type { SearchCandidateActionsProps } from '../../types/SearchCandidateActionsProps';
import { EngagementPanel } from '../engagement/EngagementPanel';
import { describeCandidate } from '../../helpers/describeCandidate';
import { toSearchCandidateMenu } from '../../helpers/toSearchCandidateMenu';

export function SearchCandidateActions({ candidate }: SearchCandidateActionsProps) {
  const engagement = useEngagement(candidate.candidateUserId);
  const personName = describeCandidate(candidate);
  return (
    <>
      {!engagement.isComposing && <PremiumButton label="Send interest" accessibilityLabel={`Send interest to ${personName}`} variant="gold" onPress={engagement.compose} />}
      <OverflowMenu actions={toSearchCandidateMenu(engagement.shortlist, candidate.profileId)} title={personName} />
      <EngagementPanel engagement={engagement} />
    </>
  );
}
