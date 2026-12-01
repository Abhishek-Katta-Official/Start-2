import { useMutation, useQueryClient } from '@tanstack/react-query';
import { router } from 'expo-router';
import { membersApi, type MemberAccount } from '@matrimony/api-client';

export function useChoosePath() {
  const queryClient = useQueryClient();
  const onSuccess = (member: MemberAccount) => {
    queryClient.setQueryData(['member', 'me'], member);
    router.navigate(member.matchmakingPath === 'SelfService' ? '/plans' : '/bureau');
  };
  return useMutation({ mutationFn: membersApi.choosePath, onSuccess });
}
