import { useQuery } from '@tanstack/react-query';
import { historyApi } from '@matrimony/api-client';

export function useMemberHistory(userId: string) {
  return useQuery({ queryKey: ['history', 'member', userId], queryFn: () => historyApi.list({ memberUserId: userId, take: 100 }) });
}
