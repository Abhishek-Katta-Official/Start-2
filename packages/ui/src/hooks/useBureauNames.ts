import { useQuery } from '@tanstack/react-query';
import { bureauApi } from '@matrimony/api-client';
import { mapBureauNames } from '../mappers/bureauNamesMapper';

export function useBureauNames() {
  const branches = useQuery({ queryKey: ['bureau', 'branches'], queryFn: bureauApi.listBranches, staleTime: 300_000 });
  const tenants = useQuery({ queryKey: ['bureau', 'tenants'], queryFn: bureauApi.listTenants, staleTime: 300_000 });
  return mapBureauNames(branches.data ?? [], tenants.data ?? []);
}
