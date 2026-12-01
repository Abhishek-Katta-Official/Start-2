import { FormCard, PremiumButton, ProfileSummaryCard } from '@matrimony/ui';
import { describeProfileMeta } from '../../helpers/describeProfileMeta';
import type { CandidatePickerProps } from '../../types/CandidatePickerProps';

export function CandidatePicker({ candidates, onAdd }: CandidatePickerProps) {
  return (
    <FormCard title="Add a candidate" subtitle="Published profiles the engine did not recommend today. Your pick skips the Must Have filters.">
      {candidates.map((candidate) => (
        <ProfileSummaryCard key={candidate.id} name={candidate.displayName} initials={candidate.initials} meta={describeProfileMeta(candidate)} badges={['Verified']}>
          <PremiumButton label="Add" variant="gold" onPress={() => onAdd(candidate)} />
        </ProfileSummaryCard>
      ))}
    </FormCard>
  );
}
