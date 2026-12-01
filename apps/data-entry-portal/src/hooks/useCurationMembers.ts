import { useQuery } from '@tanstack/react-query';
import { bureauApi, membersApi, nullWhenNotFound, profilesApi } from '@matrimony/api-client';
import { listPublishedProfiles, mapCurationMembers } from '../mappers/curationMapper';

export function useCurationMembers() {
  const matchmaker = useQuery({ queryKey: ['matchmaker', 'me'], queryFn: () => bureauApi.readMyMatchmakerRecord().catch(nullWhenNotFound) });
  const assigned = useQuery({ queryKey: ['assigned', matchmaker.data?.id], queryFn: () => membersApi.listAssigned(matchmaker.data!.id), enabled: !!matchmaker.data });
  const profiles = useQuery({ queryKey: ['staff-search', 'all'], queryFn: () => profilesApi.searchAsStaff({ pageSize: 50 }) });
  const published = listPublishedProfiles(profiles.data?.items);
  return { matchmaker, error: assigned.error ?? profiles.error, members: mapCurationMembers(assigned.data, published), published };
}
