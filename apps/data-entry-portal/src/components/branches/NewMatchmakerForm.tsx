import { FormCard, PremiumButton, SelectField, TextField } from '@matrimony/ui';
import { useMyPermissionCodes } from '../../hooks/useMyPermissionCodes';
import { useNewMatchmaker } from '../../hooks/useNewMatchmaker';
import type { NewMatchmakerFormProps } from '../../types/NewMatchmakerFormProps';
import { MatchmakerProfileFields } from './MatchmakerProfileFields';

export function NewMatchmakerForm(props: NewMatchmakerFormProps) {
  const { form, candidates, choose, isReady, add } = useNewMatchmaker(props);
  return useMyPermissionCodes().includes('MATCHMAKER.RECORD.MANAGE') && candidates.length > 0 ? (
    <FormCard title="Add a matchmaker" subtitle="Someone with the matchmaker role at this branch, who has no matchmaker record yet.">
      <SelectField label="Person" options={candidates.map((candidate) => candidate.displayName)} selected={form.values.person ? [form.values.person] : []} onChange={(selected) => choose(selected[0] ?? '')} isRequired />
      <MatchmakerProfileFields form={form} />
      <TextField label="Member limit" value={form.values.capacityLimit} onChangeText={form.bind('capacityLimit')} keyboardType="number-pad" hint="From 1 to 500." maxLength={3} isRequired />
      <PremiumButton label="Add matchmaker" variant="primary" isDisabled={!isReady} onPress={add} />
    </FormCard>
  ) : null;
}
