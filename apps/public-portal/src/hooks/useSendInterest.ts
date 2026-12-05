import { useMutation, useQueryClient } from '@tanstack/react-query';
import { interestsApi, type SendInterestRequest } from '@matrimony/api-client';

export function useSendInterest() {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: (body: SendInterestRequest) => interestsApi.send(body),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['interests', 'me'] }),
  });
}
