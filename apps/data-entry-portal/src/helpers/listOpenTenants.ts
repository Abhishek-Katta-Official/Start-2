import type { EffectivePermissions, Tenant } from '@matrimony/api-client';

export function listOpenTenants(tenants: readonly Tenant[], grants: EffectivePermissions['grants']) {
  const creating = grants.filter((grant) => grant.permissionCode === 'BRANCH.CREATE');
  const isPlatformWide = creating.some((grant) => !grant.tenantId);
  return tenants.filter((tenant) => tenant.status === 'Active' && (isPlatformWide || creating.some((grant) => grant.tenantId === tenant.id)));
}
