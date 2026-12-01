import { ActionRow, ChoiceChips, FormCard, Notice, TextField, describeError, useFormState } from '@matrimony/ui';
import type { NewRoleCardProps } from '../../types/NewRoleCardProps';

export function NewRoleCard({ view }: NewRoleCardProps) {
  const form = useFormState({ code: '', name: '', description: '', scopeType: 'Branch' });
  return (
    <FormCard title="Create a role" subtitle="Start empty, then choose its permissions.">
      {view.create.error && <Notice tone="danger" title={describeError(view.create.error) ?? ''} />}
      <TextField label="Code" value={form.values.code} onChangeText={form.bind('code')} placeholder="SUPPORT_DESK" isRequired />
      <TextField label="Name" value={form.values.name} onChangeText={form.bind('name')} isRequired />
      <TextField label="Description" value={form.values.description} onChangeText={form.bind('description')} />
      <ChoiceChips label="Scope" options={['Platform', 'Tenant', 'Branch', 'User']} selected={[form.values.scopeType]} onChange={(selected) => form.bind('scopeType')(selected[0] ?? 'Branch')} />
      <ActionRow actions={[{ label: 'Create role', onPress: () => view.create.mutate({ ...form.values, isActive: true }) }]} />
    </FormCard>
  );
}
