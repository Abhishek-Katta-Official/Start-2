import { useQuery } from '@tanstack/react-query';
import { profilesApi } from '@matrimony/api-client';
import { listPublishedProfiles } from '../mappers/curationMapper';

export function usePublishedProfiles() {
  const profiles = useQuery({ queryKey: ['staff-search', 'all'], queryFn: () => profilesApi.searchAsStaff({ pageSize: 50 }) });
  return { published: listPublishedProfiles(profiles.data?.items), error: profiles.error };
}
