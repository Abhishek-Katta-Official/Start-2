import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { interestsApi, type InterestAction, type InterestActionRequest } from '@matrimony/api-client';
import type { InterestActionInput } from '../types/InterestActionInput';

export function useInterestInbox() {
  const queryClient = useQueryClient();
  const refresh = () => queryClient.invalidateQueries({ queryKey: ['interests', 'me'] });
  const inbox = useQuery({ queryKey: ['interests', 'me'], queryFn: () => interestsApi.readInbox() });
  const act = useMutation({ mutationFn: (input: InterestActionInput) => interestsApi.act(input.interestId, input.action, input.request), onSuccess: refresh, onError: refresh });
  return { inbox, act, onAct: (interestId: string, action: InterestAction, request?: InterestActionRequest) => act.mutate({ interestId, action, request }) };
}
