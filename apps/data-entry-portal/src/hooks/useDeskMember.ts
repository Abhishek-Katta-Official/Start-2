import { useQuery } from '@tanstack/react-query';
import { matchmakerDeskApi, matchmakerKeys } from '@matrimony/api-client';

export function useDeskMember(memberUserId: string) {
  return useQuery({ queryKey: matchmakerKeys.deskMember(memberUserId), queryFn: () => matchmakerDeskApi.readMember(memberUserId) });
}
