import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { identityAdminApi, type UserDetails } from '@matrimony/api-client';

export function useUserDetails(userId: string) {
  const queryClient = useQueryClient();
  const details = useQuery({ queryKey: ['identity-user', userId], queryFn: () => identityAdminApi.readUser(userId) });
  const change = useMutation({
    mutationFn: (operation: (id: string) => Promise<UserDetails>) => operation(userId),
    onSuccess: (updated) => {
      queryClient.setQueryData(['identity-user', userId], updated);
      void queryClient.invalidateQueries({ queryKey: ['identity-users'] });
    },
  });
  return { details, change };
}
