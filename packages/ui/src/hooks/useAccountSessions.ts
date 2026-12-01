import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { accountApi } from '@matrimony/api-client';

export function useAccountSessions() {
  const queryClient = useQueryClient();
  const sessions = useQuery({ queryKey: ['account', 'sessions'], queryFn: accountApi.listSessions });
  const revoke = useMutation({ mutationFn: accountApi.revokeSession, onSuccess: (list) => queryClient.setQueryData(['account', 'sessions'], list) });
  return { sessions, revoke };
}
