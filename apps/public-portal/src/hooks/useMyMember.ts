import { useQuery } from '@tanstack/react-query';
import { membersApi, nullWhenNotFound } from '@matrimony/api-client';

export function useMyMember() {
  return useQuery({ queryKey: ['member', 'me'], queryFn: () => membersApi.readMine().catch(nullWhenNotFound) });
}
