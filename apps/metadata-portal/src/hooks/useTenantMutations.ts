import { useMutation, useQueryClient } from '@tanstack/react-query';
import { tenantKeys, tenantsApi } from '@matrimony/api-client';
import type { TenantChangeInput } from '../types/TenantChangeInput';

export function useTenantMutations() {
  const queryClient = useQueryClient();
  const refresh = () => queryClient.invalidateQueries({ queryKey: tenantKeys.all });
  const create = useMutation({ mutationFn: tenantsApi.create, onSuccess: refresh });
  const change = useMutation({ mutationFn: (input: TenantChangeInput) => tenantsApi.changeStatus(input.tenantId, input.route, input.body), onSuccess: refresh });
  const resume = useMutation({ mutationFn: tenantsApi.resumeProvisioning, onSuccess: refresh });
  return { create, change, resume, error: create.error ?? change.error ?? resume.error };
}
