import type { Branch, EffectivePermissions } from '@matrimony/api-client';

export const findOwnBranchId = (scoped: Branch[], grants: EffectivePermissions['grants'], matchmakerBranchId?: string) =>
  matchmakerBranchId ?? grants.find((grant) => grant.scopeType === 'Branch' && grant.branchId)?.branchId ?? (scoped.length === 1 ? scoped[0].id : '');
