import { useMutation, useQueryClient } from '@tanstack/react-query';
import type { Branch, Matchmaker } from '@matrimony/api-client';
import { openPaymentPage } from '../helpers/openPaymentPage';
import { subscribeToBureau } from '../helpers/subscribeToBureau';
import type { BureauSubscriptionResult } from '../types/BureauSubscriptionResult';

export function useBureauSubscription(branch: Branch | undefined, matchmaker: Matchmaker | undefined) {
  const queryClient = useQueryClient();
  const onSuccess = (result: BureauSubscriptionResult) => {
    queryClient.setQueryData(['member', 'me'], result.member);
    return openPaymentPage(result.checkout);
  };
  return useMutation({ mutationFn: () => subscribeToBureau(branch!, matchmaker!), onSuccess });
}
