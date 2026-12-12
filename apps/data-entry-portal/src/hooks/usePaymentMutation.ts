import { useMutation, useQueryClient } from '@tanstack/react-query';
import { paymentKeys } from '@matrimony/api-client';

export function usePaymentMutation<TResult>(mutationFn: () => Promise<TResult>, onDone: () => void) {
  const queryClient = useQueryClient();
  const onSuccess = async () => {
    await queryClient.invalidateQueries({ queryKey: paymentKeys.all });
    onDone();
  };
  return useMutation({ mutationFn, onSuccess });
}
