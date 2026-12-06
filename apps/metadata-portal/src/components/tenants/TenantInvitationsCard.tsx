import { useState } from 'react';
import { ActionRow, DataTable, FormCard, Notice, TextField, describeError } from '@matrimony/ui';
import { mapInvitationRows } from '../../mappers/tenantMapper';
import type { TenantPanelProps } from '../../types/TenantPanelProps';

export function TenantInvitationsCard({ view }: TenantPanelProps) {
  const [email, setEmail] = useState('');
  const [invitationId, selectInvitation] = useState<string | null>(null);
  const mutations = view.invitations;
  return (
    <FormCard title="Owner and staff invitations" subtitle="Tokens are e-mailed once and stored only as a hash. Choose a row to resend or revoke it.">
      {mutations.error && <Notice tone="danger" title={describeError(mutations.error) ?? ''} />}
      <DataTable title="Invitations" columns={['E-mail', 'Role', 'Expires', 'Sent', 'Status']} rows={mapInvitationRows(view.records.invitations.data, selectInvitation)} emptyMessage="No invitations." />
      <ActionRow actions={invitationId ? [
        { label: 'Resend selected', onPress: () => mutations.resend.mutate(invitationId) },
        { label: 'Revoke selected', onPress: () => mutations.revoke.mutate(invitationId), variant: 'ghost' },
      ] : []} />
      <TextField label="Invite by e-mail" value={email} onChangeText={setEmail} keyboardType="email-address" />
      <ActionRow actions={[{ label: 'Send invitation', onPress: () => mutations.invite.mutate(email, { onSuccess: () => setEmail('') }) }]} />
    </FormCard>
  );
}
