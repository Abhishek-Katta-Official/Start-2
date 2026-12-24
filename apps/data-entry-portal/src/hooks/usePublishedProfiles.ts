import { useQuery } from '@tanstack/react-query';
import { profilesApi } from '@matrimony/api-client';

export function usePublishedProfiles(ownerUserIds: string[]) {
  const request = { ownerUserIds, isPublishedOnly: true, pageSize: 100 };
  const profiles = useQuery({ queryKey: ['staff-search', 'owners', ownerUserIds], queryFn: () => profilesApi.searchAsStaff(request), enabled: ownerUserIds.length > 0 });
  return { published: profiles.data?.items ?? [], error: profiles.error, isKnown: profiles.isSuccess };
}
