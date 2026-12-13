import { useQuery } from '@tanstack/react-query';
import { profilesApi } from '@matrimony/api-client';

export function useProtectedFile(contentPath: string) {
  return useQuery({ queryKey: ['profile-file', contentPath], queryFn: () => profilesApi.readFile(contentPath), staleTime: 5 * 60 * 1000, enabled: !!contentPath });
}
