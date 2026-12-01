import { useMutation, useQueryClient } from '@tanstack/react-query';
import { historyApi } from '@matrimony/api-client';

export function useRevertChange() {
  const queryClient = useQueryClient();
  return useMutation({ mutationFn: historyApi.revert, onSuccess: () => queryClient.invalidateQueries() });
}
