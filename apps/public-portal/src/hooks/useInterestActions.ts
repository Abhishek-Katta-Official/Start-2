import { useMutation, useQueryClient } from '@tanstack/react-query';
import type { InterestAction, InterestActionRequest } from '@matrimony/api-client';
import { mapInterestMutation } from '../mappers/interestMutationMapper';
import type { InterestActionInput } from '../types/InterestActionInput';

export function useInterestActions() {
  const queryClient = useQueryClient();
  const refresh = () => queryClient.invalidateQueries({ queryKey: ['interests', 'me'] });
  const act = useMutation({ mutationFn: (input: InterestActionInput) => mapInterestMutation(input), onSuccess: refresh, onError: refresh });
  return { act, onAct: (interestId: string, action: InterestAction, request?: InterestActionRequest) => act.mutate({ interestId, action, request }) };
}
