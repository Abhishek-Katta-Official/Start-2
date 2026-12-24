import { FormCard, Notice, PremiumButton, SelectField, TextField, describeError } from '@matrimony/ui';
import { useProposalForm } from '../../hooks/useProposalForm';
import { describeProposalCandidate } from '../../mappers/proposalCandidateMapper';
import type { DeskSectionProps } from '../../types/DeskSectionProps';

export function DeskProposeCard({ detail, changes }: DeskSectionProps) {
  const form = useProposalForm(detail);
  return (
    <FormCard title="Propose a match" subtitle="The member sees it straight away. The other person is not told.">
      {form.error && <Notice tone="danger" title={describeError(form.error) ?? ''} />}
      <SelectField label="Candidate" options={form.candidates.map(describeProposalCandidate)} selected={form.choice} onChange={form.setChoice} />
      <TextField label="Why this match" value={form.reason} onChangeText={form.setReason} hint="The member will read this. At least 10 characters." multiline maxLength={500} isRequired />
      <PremiumButton label="Propose this match" variant="secondary" isDisabled={changes.isBusy || !form.candidate || form.reason.trim().length < 10} onPress={() => changes.propose({ candidateUserId: form.candidate!.ownerUserId, reason: form.reason.trim() }, form.reset)} />
    </FormCard>
  );
}
