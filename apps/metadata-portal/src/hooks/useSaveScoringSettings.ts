import { useMutation, useQueryClient } from '@tanstack/react-query';
import { matchingApi } from '@matrimony/api-client';

export function useSaveScoringSettings() {
  const queryClient = useQueryClient();
  return useMutation({ mutationFn: matchingApi.saveSettings, onSuccess: (saved) => queryClient.setQueryData(['matching', 'weights'], saved) });
}
