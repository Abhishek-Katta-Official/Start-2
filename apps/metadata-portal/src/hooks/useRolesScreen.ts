import { useState } from 'react';
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { identityAdminApi, type SaveRoleRequest } from '@matrimony/api-client';

export function useRolesScreen() {
  const queryClient = useQueryClient();
  const roles = useQuery({ queryKey: ['identity-roles'], queryFn: identityAdminApi.listRoles });
  const permissions = useQuery({ queryKey: ['identity-permissions'], queryFn: identityAdminApi.listPermissions });
  const [selectedId, setSelectedId] = useState<string | null>(null);
  const create = useMutation({ mutationFn: (body: SaveRoleRequest) => identityAdminApi.createRole(body), onSuccess: (role) => { void queryClient.invalidateQueries({ queryKey: ['identity-roles'] }); setSelectedId(role.id); } });
  return { roles, permissions, selected: roles.data?.find((role) => role.id === selectedId) ?? null, select: setSelectedId, create };
}
