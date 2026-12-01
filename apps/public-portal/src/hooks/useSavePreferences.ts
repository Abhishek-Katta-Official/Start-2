import { useMutation, useQueryClient } from '@tanstack/react-query';
import { preferencesApi } from '@matrimony/api-client';

export function useSavePreferences() {
  const queryClient = useQueryClient();
  return useMutation({ mutationFn: preferencesApi.saveMine, onSuccess: (saved) => queryClient.setQueryData(['preferences', 'me'], saved) });
}
