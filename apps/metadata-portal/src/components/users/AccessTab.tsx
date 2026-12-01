import { identityAdminApi } from '@matrimony/api-client';
import { ActionRow, ChoiceChips, DataTable, FormCard, TextField } from '@matrimony/ui';
import { useOverrideDraft } from '../../hooks/useOverrideDraft';
import type { UserTabProps } from '../../types/UserTabProps';

export function AccessTab({ user, view }: UserTabProps) {
  const draft = useOverrideDraft(user.summary.id);
  const { form } = draft;
  const branch = draft.branches.find((item) => item.name === form.values.branchName);
  return (
    <>
      <DataTable title="Permission overrides" columns={['Permission', 'Effect', 'Reason', 'Status']} rows={user.overrides.map((item) => ({ key: item.id, cells: [item.permissionCode, item.effect, item.reason, item.isActive ? 'Active' : 'Revoked'], onPress: item.isActive ? () => view.change.mutate((id) => identityAdminApi.revokeOverride(id, item.id)) : undefined }))} emptyMessage="No overrides. Roles decide this user's access." />
      <FormCard title="Add an override" subtitle="Allow or deny one permission for this user only. A deny always wins over roles.">
        <TextField label="Permission code" value={form.values.permissionCode} onChangeText={form.bind('permissionCode')} placeholder="IDENTITY.USER.VIEW" hint={`${draft.permissions.length} permissions exist; see the Permissions screen.`} />
        <ChoiceChips label="Effect" options={['Allow', 'Deny']} selected={[form.values.effect]} onChange={(selected) => form.bind('effect')(selected[0] ?? 'Allow')} />
        <TextField label="Business reason" value={form.values.reason} onChangeText={form.bind('reason')} maxLength={500} isRequired />
        <ActionRow actions={[{ label: 'Add override', onPress: () => view.change.mutate((id) => identityAdminApi.addOverride(id, { permissionCode: form.values.permissionCode.trim().toUpperCase(), effect: form.values.effect as 'Allow' | 'Deny', scopeType: 'Platform', tenantId: null, branchId: null, reason: form.values.reason, expiresOn: null })) }]} />
      </FormCard>
      <DataTable title="Tenant and branch access" columns={['Branch', 'Type', 'Default', 'Status']} rows={user.tenantAccess.map((item) => ({ key: item.id, cells: [draft.branches.find((entry) => entry.id === item.branchId)?.name ?? 'Whole bureau', item.accessType, item.isDefault ? 'Yes' : 'No', item.status], onPress: item.status === 'Active' ? () => view.change.mutate((id) => identityAdminApi.revokeTenantAccess(id, item.id)) : undefined }))} emptyMessage="No bureau access." />
      <FormCard title="Grant branch access">
        <ChoiceChips label="Branch" options={draft.branches.map((item) => item.name)} selected={branch ? [branch.name] : []} onChange={(selected) => form.bind('branchName')(selected[0] ?? '')} />
        <ActionRow actions={[{ label: 'Grant access', onPress: () => branch && view.change.mutate((id) => identityAdminApi.grantTenantAccess(id, branch.tenantId, branch.id, true)) }]} />
      </FormCard>
      <DataTable title={`Effective permissions (${draft.effective.data?.permissionCodes.length ?? 0})`} columns={['Permission', 'From']} hasStatusColumn={false} rows={(draft.effective.data?.grants ?? []).map((grant, index) => ({ key: `${grant.permissionCode}-${index}`, cells: [grant.permissionCode, `${grant.source} · ${grant.scopeType}`] }))} />
    </>
  );
}
