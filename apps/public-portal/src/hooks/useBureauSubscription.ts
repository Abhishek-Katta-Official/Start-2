import { useMutation, useQueryClient } from '@tanstack/react-query';
import { membersApi, subscriptionsApi, type Branch, type Matchmaker, type MemberAccount } from '@matrimony/api-client';

export function useBureauSubscription(branch: Branch | undefined, matchmaker: Matchmaker | undefined) {
  const queryClient = useQueryClient();
  const subscribe = async () => {
    await subscriptionsApi.subscribe('BUREAU_SERVICE', branch!.id, matchmaker!.id);
    return membersApi.assignBureau(branch!.id, matchmaker!.id);
  };
  const onSuccess = (saved: MemberAccount) => queryClient.setQueryData(['member', 'me'], saved);
  return useMutation({ mutationFn: subscribe, onSuccess });
}
