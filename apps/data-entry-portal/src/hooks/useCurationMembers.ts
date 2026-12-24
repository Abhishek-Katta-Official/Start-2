import { useQuery } from '@tanstack/react-query';
import { bureauApi, matchmakerDeskApi, matchmakerKeys, nullWhenNotFound } from '@matrimony/api-client';
import { mapCurationMembers } from '../mappers/curationMapper';
import { usePublishedProfiles } from './usePublishedProfiles';

export function useCurationMembers() {
  const matchmaker = useQuery({ queryKey: ['matchmaker', 'me'], queryFn: () => bureauApi.readMyMatchmakerRecord().catch(nullWhenNotFound) });
  const assigned = useQuery({ queryKey: matchmakerKeys.deskMembers('mine'), queryFn: () => matchmakerDeskApi.listMembers('mine'), enabled: !!matchmaker.data });
  const { published, error } = usePublishedProfiles();
  return { matchmaker, error: assigned.error ?? error, members: mapCurationMembers(assigned.data, published), published };
}
