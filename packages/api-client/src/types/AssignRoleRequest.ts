export interface AssignRoleRequest {
  roleCode: string;
  tenantId: string | null;
  branchId: string | null;
  expiresOn: string | null;
}
