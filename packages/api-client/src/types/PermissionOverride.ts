export interface PermissionOverride {
  id: string;
  permissionCode: string;
  effect: 'Allow' | 'Deny';
  scopeType: string;
  tenantId: string | null;
  branchId: string | null;
  reason: string;
  assignedOn: string;
  expiresOn: string | null;
  isActive: boolean;
}
