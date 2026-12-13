import { describeError } from '../../formatting/describeError';
import { useAccountContacts } from '../../hooks/useAccountContacts';
import { ActionRow } from '../actions/ActionRow';
import { DataTable } from '../display/DataTable';
import { DevelopmentCodeNotice } from '../feedback/DevelopmentCodeNotice';
import { FormCard } from '../layout/FormCard';
import { Notice } from '../feedback/Notice';
import { TextField } from '../inputs/TextField';

export function ContactsTab() {
  const view = useAccountContacts();
  const error = describeError(view.add.error ?? view.verify.error ?? view.change.error);
  return (
    <>
      {error && <Notice tone="danger" title={error} />}
      <DataTable
        title="Email and mobile"
        columns={['Contact', 'Type', 'Primary', 'Status']}
        rows={(view.contacts.data ?? []).map((contact) => ({
          key: contact.id,
          cells: [contact.value, contact.contactType, contact.isPrimary ? 'Primary' : 'Tap to make primary', contact.isVerified ? 'Verified' : 'Pending'],
          onPress: contact.isPrimary ? undefined : () => view.change.mutate({ id: contact.id, isRemoval: false }),
        }))}
      />
      <FormCard title={view.draft.challenge ? 'Enter the code' : 'Add an email or mobile number'} subtitle={view.draft.challenge ? `We sent a code to ${view.draft.challenge.destination}.` : 'You must verify a new contact before it can be used to sign in.'}>
        <DevelopmentCodeNotice code={view.draft.challenge?.developmentCode} />
        {view.draft.challenge
          ? <TextField label="Code" value={view.draft.code} onChangeText={(code) => view.setDraft({ ...view.draft, code })} keyboardType="number-pad" maxLength={6} />
          : <TextField label="Email or mobile number" value={view.draft.identifier} onChangeText={(identifier) => view.setDraft({ ...view.draft, identifier })} keyboardType="email-address" />}
        <ActionRow actions={[view.draft.challenge ? { label: 'Verify', onPress: () => view.verify.mutate() } : { label: 'Send code', onPress: () => view.add.mutate() }]} />
      </FormCard>
      <ActionRow actions={(view.contacts.data ?? []).filter((contact) => !contact.isPrimary).map((contact) => ({ label: `Remove ${contact.value}`, onPress: () => view.change.mutate({ id: contact.id, isRemoval: true }), variant: 'ghost' as const }))} />
    </>
  );
}
