import { useAccessGrants } from '../../hooks/useAccessGrants';
import { grantColumns, mapGrantRows } from '../../mappers/memberRowsMapper';
import { can } from '../../mappers/memberWorkspaceMapper';
import type { MemberPanelProps } from '../../types/MemberPanelProps';
import { ActionRow } from '../actions/ActionRow';
import { SelectField } from '../inputs/SelectField';
import { DataTable } from '../display/DataTable';
import { FormCard } from '../layout/FormCard';
import { FormSection } from '../layout/FormSection';
import { TextField } from '../inputs/TextField';
import { ChangeError } from './ChangeError';

const scopes = ['Membership', 'Profile', 'Communication', 'FullManagement'];

export function AccessGrantsPanel({ details }: MemberPanelProps) {
  const access = useAccessGrants(details.member.id);
  const form = access.form;
  return (
    <>
      <ChangeError error={access.change.error} />
      <DataTable title="Delegated access" columns={grantColumns} rows={mapGrantRows(access.grants.data ?? [], access.setSelected)} emptyMessage="No delegated access has been granted." />
      {access.selected?.isEffective && can(details, 'RevokeAccess') && <ActionRow actions={[{ label: 'Revoke this access now', onPress: () => access.selected && access.revoke(access.selected), variant: 'secondary' }]} />}
      {can(details, 'GrantAccess') && (
        <FormCard title="Grant access" subtitle="Access ends on the expiry date or when revoked. You can only grant access you have yourself, and only the member can let someone write in their name.">
          <FormSection title="Who and what">
            <TextField label="User ID" value={form.values.identityUserId} onChangeText={form.bind('identityUserId')} isRequired />
            <SelectField label="Scope" options={scopes} selected={[form.values.accessScope]} onChange={(selected) => form.bind('accessScope')(selected[0] ?? 'Profile')} isRequired />
            <TextField label="Expires in days (0 = never)" value={form.values.expiresInDays} onChangeText={form.bind('expiresInDays')} keyboardType="number-pad" />
            <TextField label="Reason" value={form.values.reason} onChangeText={form.bind('reason')} />
          </FormSection>
          <ActionRow actions={[{ label: access.change.isBusy ? 'Granting…' : 'Grant access', onPress: access.grant }]} />
        </FormCard>
      )}
    </>
  );
}
