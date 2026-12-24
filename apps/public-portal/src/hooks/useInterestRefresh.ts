import { useQueryClient } from '@tanstack/react-query';

export function useInterestRefresh() {
  const queryClient = useQueryClient();
  return () => void queryClient.invalidateQueries({ queryKey: ['interests'] });
}
