import { useMutation, useQueryClient } from '@tanstack/react-query';
import { identityAdminApi, type AccessRole } from '@matrimony/api-client';
import { useFormState } from '@matrimony/ui';

export function useRoleEditor(role: AccessRole) {
  const queryClient = useQueryClient();
  const form = useFormState({ name: role.name, description: role.description ?? '', isActive: role.isActive, search: '', codes: role.permissionCodes });
  const refresh = () => queryClient.invalidateQueries({ queryKey: ['identity-roles'] });
  const save = useMutation({
    mutationFn: async () => {
      await identityAdminApi.updateRole(role.id, { code: role.code, name: form.values.name, description: form.values.description, scopeType: role.scopeType, isActive: form.values.isActive });
      return identityAdminApi.setRolePermissions(role.id, form.values.codes);
    },
    onSuccess: refresh,
  });
  return { form, save };
}
