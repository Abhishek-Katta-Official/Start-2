import { useQuery } from '@tanstack/react-query';
import { historyApi, useSession } from '@matrimony/api-client';

export function useHistoryQuery(tab: string) {
  const session = useSession();
  const changedBy = tab === 'My changes' ? session?.user.userId : undefined;
  const history = useQuery({ queryKey: ['history', 'list', changedBy ?? 'all'], queryFn: () => historyApi.list({ changedBy, take: 300 }) });
  return { history, changes: (history.data ?? []).filter((change) => tab !== 'Reverted' || change.status === 'Reverted') };
}
