import { FormCard, PremiumButton, ProfileSummaryCard } from '@matrimony/ui';
import { describeProfileMeta } from '../../helpers/describeProfileMeta';
import type { EngageableCandidatesProps } from '../../types/EngageableCandidatesProps';
import { CandidateSearchField } from '../curation/CandidateSearchField';

export function EngageableCandidates({ search, candidates, onShortlist, onSend, canSend, canShortlist }: EngageableCandidatesProps) {
  return (
    <FormCard title="Candidates" subtitle={canSend && canShortlist ? 'Published profiles without an open interest with this member.' : 'Some buttons are off because the member has not allowed them.'}>
      <CandidateSearchField search={search} />
      {candidates.map((candidate) => (
        <ProfileSummaryCard key={candidate.id} name={candidate.displayName} initials={candidate.initials} meta={describeProfileMeta(candidate)}>
          <PremiumButton label="Shortlist" variant="secondary" isDisabled={!canShortlist} onPress={() => onShortlist(candidate)} />
          <PremiumButton label="Send interest" variant="gold" isDisabled={!canSend} onPress={() => onSend(candidate)} />
        </ProfileSummaryCard>
      ))}
    </FormCard>
  );
}
