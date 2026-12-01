import { useQuery } from '@tanstack/react-query';
import { bureauApi, identityAdminApi } from '@matrimony/api-client';
import { useFormState } from '@matrimony/ui';

export function useOverrideDraft(userId: string) {
  const permissions = useQuery({ queryKey: ['identity-permissions'], queryFn: identityAdminApi.listPermissions });
  const effective = useQuery({ queryKey: ['identity-user', userId, 'effective'], queryFn: () => identityAdminApi.readEffectivePermissions(userId) });
  const branches = useQuery({ queryKey: ['branches'], queryFn: bureauApi.listBranches });
  const form = useFormState({ permissionCode: '', effect: 'Allow', reason: '', branchName: '' });
  return { permissions: permissions.data ?? [], effective, branches: branches.data ?? [], form };
}
