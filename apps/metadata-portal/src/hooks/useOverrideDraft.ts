import { useQuery } from '@tanstack/react-query';
import { branchDeskApi, branchKeys, identityAdminApi } from '@matrimony/api-client';
import { useFormState } from '@matrimony/ui';

export function useOverrideDraft(userId: string) {
  const permissions = useQuery({ queryKey: ['identity-permissions'], queryFn: identityAdminApi.listPermissions });
  const effective = useQuery({ queryKey: ['identity-user', userId, 'effective'], queryFn: () => identityAdminApi.readEffectivePermissions(userId) });
  const branches = useQuery({ queryKey: branchKeys.desk(), queryFn: branchDeskApi.list });
  const form = useFormState({ permissionCode: '', effect: 'Allow', reason: '', branchName: '' });
  return { permissions: permissions.data ?? [], effective, branches: (branches.data ?? []).filter((branch) => branch.status !== 'Closed'), form };
}
