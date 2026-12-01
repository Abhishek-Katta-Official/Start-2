import { useMutation, useQueryClient } from '@tanstack/react-query';
import { usersApi } from '@matrimony/api-client';

export function useUserAdministration() {
  const queryClient = useQueryClient();
  const refresh = () => queryClient.invalidateQueries({ queryKey: ['users'] });
  const changeRole = useMutation({ mutationFn: (input: { userId: string; role: string }) => usersApi.changeRole(input.userId, input.role), onSuccess: refresh });
  const changeStatus = useMutation({ mutationFn: (input: { userId: string; status: string }) => usersApi.changeStatus(input.userId, input.status), onSuccess: refresh });
  return { changeRole, changeStatus, error: changeRole.error ?? changeStatus.error };
}
