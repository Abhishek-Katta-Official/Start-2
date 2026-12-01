import { ActionRow, ChoiceChips, FormCard, TextField, useFormState } from '@matrimony/ui';
import { caseTypes } from '../../constants/backOfficeOptions';
import { mapNewCase } from '../../mappers/backOfficeMapper';
import type { CasePanelProps } from '../../types/CasePanelProps';
import type { NewCaseForm } from '../../types/forms/NewCaseForm';

const emptyCase: NewCaseForm = { type: 'Refund', summary: '', amount: '' };

export function NewCaseCard({ view }: CasePanelProps) {
  const form = useFormState(emptyCase);
  return (
    <FormCard title="Open a case" subtitle="Record a refund, data request, merge or correction to work on.">
      <ChoiceChips label="Type" options={caseTypes} selected={[form.values.type]} onChange={(selected) => form.bind('type')(selected[0] ?? 'Refund')} />
      <TextField label="Summary" value={form.values.summary} onChangeText={form.bind('summary')} maxLength={300} />
      <TextField label="Amount in rupees (optional)" value={form.values.amount} onChangeText={form.bind('amount')} keyboardType="number-pad" />
      <ActionRow actions={[{ label: 'Open case', onPress: () => view.mutations.open.mutate(mapNewCase(form.values)) }]} />
    </FormCard>
  );
}
