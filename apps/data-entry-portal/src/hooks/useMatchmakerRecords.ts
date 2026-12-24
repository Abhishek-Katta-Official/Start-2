import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { branchKeys, matchmakerRecordsApi, type MatchmakerDeskRecord } from '@matrimony/api-client';

export function useMatchmakerRecords(branchId: string) {
  const client = useQueryClient();
  const queryKey = branchKeys.matchmakers(branchId);
  const list = useQuery({ queryKey, queryFn: () => matchmakerRecordsApi.list(branchId) });
  const change = useMutation({
    mutationFn: (call: () => Promise<MatchmakerDeskRecord[]>) => call(),
    onSuccess: (records) => client.setQueryData(queryKey, records),
    onSettled: () => Promise.all([client.invalidateQueries({ queryKey: branchKeys.all }), client.invalidateQueries({ queryKey: ['matchmakers'] })]),
  });
  return { list, change };
}
