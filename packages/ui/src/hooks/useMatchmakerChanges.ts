import { useMutation, useQueryClient } from '@tanstack/react-query';
import { matchmakerKeys, type MatchmakerService, type MatchmakerServiceApi } from '@matrimony/api-client';
import type { MatchmakerChanges } from '../types/MatchmakerChanges';

export function useMatchmakerChanges(api: MatchmakerServiceApi, cacheKey: string): MatchmakerChanges {
  const client = useQueryClient();
  const queryKey = matchmakerKeys.service(cacheKey);
  const change = useMutation({ mutationFn: (call: () => Promise<MatchmakerService>) => call(), onSuccess: (service) => client.setQueryData(queryKey, service), onError: () => client.invalidateQueries({ queryKey }) });
  return {
    error: change.error,
    isBusy: change.isPending,
    savePermission: (request) => change.mutate(() => api.savePermission(request)),
    withdrawPermission: () => change.mutate(api.withdrawPermission),
    requestChange: (reason) => change.mutate(() => api.requestChange(reason)),
    answerProposal: (proposalId, answer) => change.mutate(() => api.answerProposal(proposalId, answer)),
  };
}
