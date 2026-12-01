import { useQuery } from '@tanstack/react-query';
import { shortlistsApi } from '@matrimony/api-client';

export function useShortlist() {
  return useQuery({ queryKey: ['shortlist', 'me'], queryFn: () => shortlistsApi.read() });
}
