import { accessFlags } from '../../mappers/memberFormMapper';
import type { InviteUserFormProps } from '../../types/InviteUserFormProps';
import { ActionRow } from '../actions/ActionRow';
import { SelectField } from '../inputs/SelectField';
import { FormCard } from '../layout/FormCard';
import { FormSection } from '../layout/FormSection';
import { TextField } from '../inputs/TextField';

const relationships = ['Self', 'Parent', 'Guardian', 'Spouse', 'Representative', 'Other'];

export function InviteUserForm({ users, isStaff }: InviteUserFormProps) {
  const form = users.form;
  return (
    <FormCard title={isStaff ? 'Link or invite a person' : 'Invite a person'} subtitle="A relationship never grants access on its own. Choose exactly what they may do.">
      <FormSection title="Relationship and access">
        <SelectField label="Relationship" options={relationships} selected={[form.values.relationshipType]} onChange={(selected) => form.bind('relationshipType')(selected[0] ?? 'Other')} isRequired />
        <SelectField label="Access" options={accessFlags} selected={form.values.access} onChange={form.bind('access')} allowsMultiple />
      </FormSection>
      {isStaff && (
        <FormSection title="Link an existing account (staff)">
          <TextField label="User ID" value={form.values.identityUserId} onChangeText={form.bind('identityUserId')} hint="Leave empty to create an invitation code instead." />
          <TextField label="Reason" value={form.values.reason} onChangeText={form.bind('reason')} hint="Required when staff link an account." />
        </FormSection>
      )}
      <ActionRow actions={[{ label: users.change.isBusy ? 'Saving…' : form.values.identityUserId ? 'Link account' : 'Create invitation', onPress: users.link }]} />
    </FormCard>
  );
}
