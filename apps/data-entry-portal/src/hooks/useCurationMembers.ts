import { useQuery } from '@tanstack/react-query';
import { bureauApi, matchmakerDeskApi, matchmakerKeys, nullWhenNotFound } from '@matrimony/api-client';
import { mapCurationMember } from '../mappers/curationMapper';
import { usePublishedProfiles } from './usePublishedProfiles';

export function useCurationMembers() {
  const matchmaker = useQuery({ queryKey: ['matchmaker', 'me'], queryFn: () => bureauApi.readMyMatchmakerRecord().catch(nullWhenNotFound) });
  const assigned = useQuery({ queryKey: matchmakerKeys.deskMembers('mine'), queryFn: () => matchmakerDeskApi.listMembers('mine'), enabled: !!matchmaker.data });
  const { published, error } = usePublishedProfiles((assigned.data ?? []).map((member) => member.memberUserId));
  return { matchmaker, error: assigned.error ?? error, members: published.map(mapCurationMember) };
}
