import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { branchDeskApi, branchKeys, identityAdminApi } from '@matrimony/api-client';

export function useRoleAssignmentDraft() {
  const roles = useQuery({ queryKey: ['identity-roles'], queryFn: identityAdminApi.listRoles });
  const branches = useQuery({ queryKey: branchKeys.desk(), queryFn: branchDeskApi.list });
  const [roleCode, setRoleCode] = useState('');
  const [branchId, setBranchId] = useState('');
  const role = roles.data?.find((item) => item.code === roleCode);
  return { roles: roles.data ?? [], branches: (branches.data ?? []).filter((branch) => branch.status !== 'Closed'), role, roleCode, setRoleCode, branchId, setBranchId };
}
