export interface PermissionOverrideRequest {
  permissionCode: string;
  effect: 'Allow' | 'Deny';
  scopeType: string;
  tenantId: string | null;
  branchId: string | null;
  reason: string;
  expiresOn: string | null;
}
