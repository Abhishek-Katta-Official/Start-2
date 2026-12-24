import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { accountApi, branchDeskApi, branchKeys, bureauApi } from '@matrimony/api-client';
import { useFormState } from '@matrimony/ui';
import { listOpenTenants } from '../helpers/listOpenTenants';
import { openBranch } from '../helpers/openBranch';
import { emptyBranchForm, mapCreateBranchRequest } from '../mappers/branchFormMapper';

export function useNewBranch() {
  const [client, form] = [useQueryClient(), useFormState(emptyBranchForm)];
  const all = useQuery({ queryKey: ['bureau', 'tenants'], queryFn: bureauApi.listTenants });
  const permissions = useQuery({ queryKey: ['permissions', 'me'], queryFn: accountApi.readPermissions });
  const tenants = listOpenTenants(all.data ?? [], permissions.data?.grants ?? []);
  const create = useMutation({ mutationFn: () => branchDeskApi.create(mapCreateBranchRequest(form.values, tenants)), onSuccess: (detail) => client.invalidateQueries({ queryKey: branchKeys.all }).then(() => openBranch(detail.branch.id)) });
  return { form, tenantNames: tenants.map((tenant) => tenant.name), create };
}
