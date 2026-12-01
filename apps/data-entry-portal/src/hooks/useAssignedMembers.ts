import { useQuery } from '@tanstack/react-query';
import { bureauApi, membersApi, nullWhenNotFound, profilesApi } from '@matrimony/api-client';
import { mapAssignedMemberCards } from '../mappers/assignedMemberMapper';

export function useAssignedMembers() {
  const matchmaker = useQuery({ queryKey: ['matchmaker', 'me'], queryFn: () => bureauApi.readMyMatchmakerRecord().catch(nullWhenNotFound) });
  const assigned = useQuery({ queryKey: ['assigned', matchmaker.data?.id], queryFn: () => membersApi.listAssigned(matchmaker.data!.id), enabled: !!matchmaker.data });
  const profiles = useQuery({ queryKey: ['staff-search', 'all'], queryFn: () => profilesApi.searchAsStaff({ pageSize: 50 }) });
  return { matchmaker, error: assigned.error ?? profiles.error, cards: mapAssignedMemberCards(assigned.data, profiles.data?.items) };
}
