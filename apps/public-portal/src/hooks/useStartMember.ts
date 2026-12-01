import { useMutation, useQueryClient } from '@tanstack/react-query';
import { router } from 'expo-router';
import { membersApi, type MemberAccount } from '@matrimony/api-client';

export function useStartMember() {
  const queryClient = useQueryClient();
  const onSuccess = (saved: MemberAccount) => {
    queryClient.setQueryData(['member', 'me'], saved);
    router.navigate('/profile-wizard');
  };
  return useMutation({ mutationFn: membersApi.start, onSuccess });
}
