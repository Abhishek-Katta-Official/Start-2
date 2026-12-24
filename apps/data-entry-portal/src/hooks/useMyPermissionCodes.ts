import { useQuery } from '@tanstack/react-query';
import { accountApi } from '@matrimony/api-client';

export function useMyPermissionCodes() {
  const permissions = useQuery({ queryKey: ['permissions', 'me'], queryFn: accountApi.readPermissions });
  return permissions.data?.permissionCodes ?? [];
}
