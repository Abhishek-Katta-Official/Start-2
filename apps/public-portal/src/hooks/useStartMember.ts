import { useMutation, useQueryClient } from '@tanstack/react-query';
import { router } from 'expo-router';
import type { MemberAccount } from '@matrimony/api-client';
import { startMembership } from '../helpers/startMembership';

export function useStartMember() {
  const queryClient = useQueryClient();
  const onSuccess = (saved: MemberAccount) => {
    queryClient.setQueryData(['member', 'me'], saved);
    router.navigate('/profile-wizard');
  };
  return useMutation({ mutationFn: ({ profileFor, consents }: { profileFor: string; consents: string[] }) => startMembership(profileFor, consents), onSuccess });
}
