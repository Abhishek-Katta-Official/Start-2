import { useQuery } from '@tanstack/react-query';
import { memberAdministrationApi, memberKeys } from '@matrimony/api-client';
import { mapFieldLookup } from '../mappers/memberFieldMapper';

export function useMemberFields(tenantId?: string | null, branchId?: string | null) {
  const fields = useQuery({ queryKey: memberKeys.administration(`effective-${tenantId}-${branchId}`), queryFn: () => memberAdministrationApi.readFields(tenantId, branchId), staleTime: 60_000 });
  return mapFieldLookup(fields.data ?? []);
}
