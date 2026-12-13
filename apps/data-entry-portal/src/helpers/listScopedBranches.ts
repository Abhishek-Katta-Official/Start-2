import type { Branch, EffectivePermissions } from '@matrimony/api-client';

type Grant = EffectivePermissions['grants'][number];

const coversBranch = (grant: Grant, branch: Branch) =>
  grant.scopeType === 'Platform' || (grant.scopeType === 'Tenant' && grant.tenantId === branch.tenantId) || (grant.scopeType === 'Branch' && grant.branchId === branch.id);

export const listScopedBranches = (branches: Branch[], grants: Grant[]) =>
  grants.length === 0 ? branches : branches.filter((branch) => grants.some((grant) => coversBranch(grant, branch)));
