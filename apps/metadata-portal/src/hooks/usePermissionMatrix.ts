import { useState } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { identityAdminApi } from '@matrimony/api-client';
import { savePermissionMatrix } from '../helpers/savePermissionMatrix';

export function usePermissionMatrix() {
  const queryClient = useQueryClient();
  const roles = useQuery({ queryKey: ['identity-roles'], queryFn: identityAdminApi.listRoles });
  const permissions = useQuery({ queryKey: ['identity-permissions'], queryFn: identityAdminApi.listPermissions });
  const [edits, setEdits] = useState<Record<string, string[]>>({});
  const save = useMutation({ mutationFn: () => savePermissionMatrix(edits), onSuccess: () => queryClient.invalidateQueries({ queryKey: ['identity-roles'] }).then(() => setEdits({})) });
  return { roles: roles.data ?? [], permissions: permissions.data ?? [], edits, setEdits, save };
}
