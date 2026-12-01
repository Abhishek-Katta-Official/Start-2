import { identityAdminApi } from '@matrimony/api-client';
import { ActionRow, ChoiceChips, DataTable, FormCard, Notice } from '@matrimony/ui';
import { useRoleAssignmentDraft } from '../../hooks/useRoleAssignmentDraft';
import { mapAssignRequest, mapAssignmentRows } from '../../mappers/roleAssignmentMapper';
import type { UserTabProps } from '../../types/UserTabProps';

export function RolesTab({ user, view }: UserTabProps) {
  const draft = useRoleAssignmentDraft();
  const branch = draft.branches.find((item) => item.id === draft.branchId);
  return (
    <>
      <DataTable title="Role assignments" columns={['Role', 'Scope', 'Assigned', 'Status']} rows={mapAssignmentRows(user.roles, draft.branches, (id) => view.change.mutate((userId) => identityAdminApi.revokeRole(userId, id)))} emptyMessage="No roles assigned." />
      <Notice tone="info" title="Tap an active role to revoke it." />
      <FormCard title="Assign a role" subtitle="Branch and tenant roles apply only inside the chosen bureau and branch.">
        <ChoiceChips label="Role" options={draft.roles.filter((role) => role.isActive).map((role) => role.name)} selected={draft.role ? [draft.role.name] : []} onChange={(selected) => draft.setRoleCode(draft.roles.find((role) => role.name === selected[0])?.code ?? '')} />
        {(draft.role?.scopeType === 'Branch' || draft.role?.scopeType === 'Tenant') && (
          <ChoiceChips label={draft.role.scopeType === 'Branch' ? 'Branch' : 'Bureau (any of its branches)'} options={draft.branches.map((item) => item.name)} selected={branch ? [branch.name] : []} onChange={(selected) => draft.setBranchId(draft.branches.find((item) => item.name === selected[0])?.id ?? '')} />
        )}
        <ActionRow actions={[{ label: 'Assign role', onPress: () => view.change.mutate((userId) => identityAdminApi.assignRole(userId, mapAssignRequest(draft.roleCode, draft.role?.scopeType, branch))) }]} />
      </FormCard>
    </>
  );
}
