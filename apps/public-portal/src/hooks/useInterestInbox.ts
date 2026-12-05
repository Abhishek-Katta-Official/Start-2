import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { interestsApi, type InterestAction } from '@matrimony/api-client';

export function useInterestInbox() {
  const queryClient = useQueryClient();
  const inbox = useQuery({ queryKey: ['interests', 'me'], queryFn: () => interestsApi.readInbox() });
  const act = useMutation({
    mutationFn: ({ interestId, action }: { interestId: string; action: InterestAction }) => interestsApi.act(interestId, action),
    onSuccess: () => queryClient.invalidateQueries({ queryKey: ['interests', 'me'] }),
  });
  return { inbox, act, onAct: (interestId: string, action: InterestAction) => act.mutate({ interestId, action }) };
}
