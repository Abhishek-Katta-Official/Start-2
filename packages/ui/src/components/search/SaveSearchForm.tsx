import { searchOptions } from '../../constants/searchOptions';
import { useFormState } from '../../hooks/useFormState';
import type { SaveSearchFormProps } from '../../types/SaveSearchFormProps';
import type { SaveSearchFormValues } from '../../types/SaveSearchFormValues';
import { ChoiceChips } from '../ChoiceChips';
import { FormCard } from '../FormCard';
import { PremiumButton } from '../PremiumButton';
import { TextField } from '../TextField';

const initialValues: SaveSearchFormValues = { name: '', alertFrequency: ['None'] };

export function SaveSearchForm({ onSave }: SaveSearchFormProps) {
  const form = useFormState(initialValues);
  return (
    <FormCard title="Save this search" subtitle="Run it again later, or get told when new profiles match.">
      <TextField label="Name" value={form.values.name} onChangeText={form.bind('name')} maxLength={100} isRequired />
      <ChoiceChips label="New match alerts" options={searchOptions.alertFrequencies} selected={form.values.alertFrequency} onChange={form.bind('alertFrequency')} />
      <PremiumButton label="Save search" variant="secondary" onPress={() => onSave(form.values.name, form.values.alertFrequency[0] ?? 'None')} />
    </FormCard>
  );
}
