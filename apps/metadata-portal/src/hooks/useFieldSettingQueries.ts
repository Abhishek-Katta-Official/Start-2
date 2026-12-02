import { useQuery } from '@tanstack/react-query';
import { memberAdministrationApi, memberKeys } from '@matrimony/api-client';
import type { BureauNames } from '@matrimony/ui';

export function useFieldSettingQueries(scope: string, scopeId: string | null, names: BureauNames) {
  const tenantId = scope === 'Tenant' ? scopeId : names.branches.find((branch) => branch.id === scopeId)?.tenantId ?? null;
  const settings = useQuery({ queryKey: memberKeys.administration(`fields-${scope}-${scopeId}`), queryFn: () => memberAdministrationApi.listFieldSettings(scope, scopeId), enabled: scope === 'Platform' || Boolean(scopeId) });
  const effective = useQuery({ queryKey: memberKeys.administration(`effective-${scope}-${scopeId}`), queryFn: () => memberAdministrationApi.readFields(tenantId, scope === 'Branch' ? scopeId : null) });
  return { settings, effective };
}
