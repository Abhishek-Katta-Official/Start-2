import { useQuery } from '@tanstack/react-query';
import { nullWhenNotFound, profilesApi } from '@matrimony/api-client';

export function useProfileView(profileId: string) {
  return useQuery({ queryKey: ['profile', 'view', profileId], queryFn: () => profilesApi.view(profileId).catch(nullWhenNotFound), enabled: !!profileId });
}
