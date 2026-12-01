export interface TenantAccess {
  id: string;
  tenantId: string;
  branchId: string | null;
  accessType: string;
  status: string;
  isDefault: boolean;
  grantedOn: string;
  expiresOn: string | null;
}
