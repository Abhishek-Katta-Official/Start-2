import { useQuery } from '@tanstack/react-query';
import { nullWhenNotFound, profilesApi } from '@matrimony/api-client';

export function useMyProfile() {
  return useQuery({ queryKey: ['profile', 'me'], queryFn: () => profilesApi.readMine().catch(nullWhenNotFound) });
}
