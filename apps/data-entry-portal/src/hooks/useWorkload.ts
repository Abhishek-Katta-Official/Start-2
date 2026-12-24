import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { matchmakerDeskApi, matchmakerKeys, type MatchmakerWorkload } from '@matrimony/api-client';

export function useWorkload(canView: boolean) {
  const client = useQueryClient();
  const workload = useQuery({ queryKey: matchmakerKeys.workload(), queryFn: matchmakerDeskApi.listWorkload, enabled: canView });
  const store = (rows: MatchmakerWorkload[]) => client.setQueryData(matchmakerKeys.workload(), rows);
  const save = useMutation({ mutationFn: (input: { matchmakerId: string; limit: number }) => matchmakerDeskApi.saveCapacity(input.matchmakerId, input.limit), onSuccess: store });
  return { workload, save };
}
