import { FormCard, PremiumButton, ProfileSummaryCard } from '@matrimony/ui';
import { describeProfileMeta } from '../../helpers/describeProfileMeta';
import type { EngageableCandidatesProps } from '../../types/EngageableCandidatesProps';

export function EngageableCandidates({ candidates, onShortlist, onSend }: EngageableCandidatesProps) {
  return (
    <FormCard title="Candidates" subtitle="Published profiles without an open interest with this member.">
      {candidates.map((candidate) => (
        <ProfileSummaryCard key={candidate.id} name={candidate.displayName} initials={candidate.initials} meta={describeProfileMeta(candidate)} badges={['Verified']}>
          <PremiumButton label="Shortlist" variant="secondary" onPress={() => onShortlist(candidate)} />
          <PremiumButton label="Send interest" variant="gold" onPress={() => onSend(candidate)} />
        </ProfileSummaryCard>
      ))}
    </FormCard>
  );
}
