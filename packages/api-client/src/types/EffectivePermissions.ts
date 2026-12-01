export interface EffectivePermissions {
  permissionCodes: string[];
  grants: { permissionCode: string; source: string; scopeType: string; tenantId: string | null; branchId: string | null }[];
  deniedCodes: string[];
}
