import { FormCard, PremiumButton, TextField } from '@matrimony/ui';
import { useCreateShortlistForm } from '../../hooks/useCreateShortlistForm';
import type { CreateShortlistFormProps } from '../../types/CreateShortlistFormProps';

export function CreateShortlistForm({ onCreate }: CreateShortlistFormProps) {
  const { form, submit } = useCreateShortlistForm(onCreate);
  return (
    <FormCard title="New shortlist" subtitle="Group the profiles you like, for example Strong matches or Family review.">
      <TextField label="Name" value={form.values.name} onChangeText={form.bind('name')} maxLength={60} isRequired />
      <TextField label="Description" value={form.values.description} onChangeText={form.bind('description')} maxLength={300} />
      <PremiumButton label="Create shortlist" onPress={submit} />
    </FormCard>
  );
}
