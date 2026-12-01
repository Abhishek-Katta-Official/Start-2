import { useMutation, useQueryClient } from '@tanstack/react-query';
import { matchingApi } from '@matrimony/api-client';

export function useDismissRecommendation() {
  const queryClient = useQueryClient();
  return useMutation({ mutationFn: matchingApi.dismiss, onSuccess: (remaining) => queryClient.setQueryData(['recommendations', 'me'], remaining) });
}
