import { FormCard, PremiumButton, SelectField, TextField, useFormState } from '@matrimony/ui';
import { checkDecisions } from '../../constants/checkDecisions';
import { mapCheckDecisionForm, mapCheckDecisionRequest, needsReason } from '../../mappers/checkReviewMapper';
import type { CheckReviewProps } from '../../types/CheckReviewProps';

export function CheckDecisionForm({ file, review }: CheckReviewProps) {
  const form = useFormState(mapCheckDecisionForm());
  return (
    <FormCard title="Your decision" subtitle="Open every document first. The member is told the outcome and the reason you choose.">
      <SelectField label="Decision" options={Object.keys(checkDecisions)} selected={form.values.decision} onChange={form.bind('decision')} isRequired />
      {needsReason(form.values) && <SelectField label="Reason the member sees" options={file.reasons.map((reason) => reason.memberMessage)} selected={form.values.reason} onChange={form.bind('reason')} isRequired />}
      <TextField label="Note for reviewers" value={form.values.notes} onChangeText={form.bind('notes')} multiline maxLength={500} hint="Members do not see this." />
      <PremiumButton label="Save decision" variant="gold" isDisabled={review.isBusy} onPress={() => review.decide(mapCheckDecisionRequest(form.values, file))} />
    </FormCard>
  );
}
