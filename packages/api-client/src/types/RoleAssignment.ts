export interface RoleAssignment {
  id: string;
  roleCode: string;
  roleName: string;
  scopeType: string;
  tenantId: string | null;
  branchId: string | null;
  assignedOn: string;
  expiresOn: string | null;
  isActive: boolean;
  isEffective: boolean;
}
