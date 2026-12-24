import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { branchDeskApi, branchKeys, bureauApi } from '@matrimony/api-client';
import { useFormState } from '@matrimony/ui';
import { openBranch } from '../helpers/openBranch';
import { emptyBranchForm, mapCreateBranchRequest } from '../mappers/branchFormMapper';

export function useNewBranch() {
  const client = useQueryClient();
  const form = useFormState(emptyBranchForm);
  const tenants = useQuery({ queryKey: ['bureau', 'tenants'], queryFn: bureauApi.listTenants });
  const create = useMutation({
    mutationFn: () => branchDeskApi.create(mapCreateBranchRequest(form.values, tenants.data ?? [])),
    onSuccess: (detail) => client.invalidateQueries({ queryKey: branchKeys.all }).then(() => openBranch(detail.branch.id)),
  });
  return { form, tenantNames: (tenants.data ?? []).filter((tenant) => tenant.status === 'Active').map((tenant) => tenant.name), create };
}
