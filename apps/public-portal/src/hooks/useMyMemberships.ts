import { useQuery } from '@tanstack/react-query';
import { memberKeys, membersApi } from '@matrimony/api-client';

export function useMyMemberships() {
  return useQuery({ queryKey: memberKeys.mine(), queryFn: membersApi.listMyMemberships });
}
