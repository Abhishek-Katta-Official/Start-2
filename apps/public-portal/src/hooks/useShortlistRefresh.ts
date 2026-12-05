import { useQueryClient } from '@tanstack/react-query';
import { shortlistKeys } from '@matrimony/api-client';

export function useShortlistRefresh() {
  const queryClient = useQueryClient();
  return () => queryClient.invalidateQueries({ queryKey: shortlistKeys.all });
}
