import type { AssignRoleRequest, BranchDeskItem, RoleAssignment } from '@matrimony/api-client';
import type { DataTableRow } from '@matrimony/ui';

export const describeScope = (assignment: { scopeType: string; branchId: string | null }, branches: BranchDeskItem[]) =>
  assignment.branchId ? `${assignment.scopeType} · ${branches.find((branch) => branch.id === assignment.branchId)?.name ?? 'branch'}` : assignment.scopeType;

export const mapAssignmentRows = (assignments: RoleAssignment[], branches: BranchDeskItem[], onRevoke: (id: string) => void): DataTableRow[] =>
  assignments.map((assignment) => ({
    key: assignment.id,
    cells: [assignment.roleName, describeScope(assignment, branches), new Date(assignment.assignedOn).toLocaleDateString(), assignment.isEffective ? 'Active' : 'Revoked'],
    onPress: assignment.isEffective ? () => onRevoke(assignment.id) : undefined,
  }));

export const mapAssignRequest = (roleCode: string, scopeType: string | undefined, branch: BranchDeskItem | undefined): AssignRoleRequest => ({
  roleCode,
  tenantId: scopeType === 'Tenant' || scopeType === 'Branch' ? branch?.tenantId ?? null : null,
  branchId: scopeType === 'Branch' ? branch?.id ?? null : null,
  expiresOn: null,
});
