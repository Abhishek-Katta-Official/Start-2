import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { interestsApi, type InterestAction, type InterestInbox, type SendInterestRequest } from '@matrimony/api-client';

export function useAssistedInterests(memberUserId: string) {
  const queryClient = useQueryClient();
  const store = (inbox: InterestInbox) => queryClient.setQueryData(['assisted-interests', memberUserId], inbox);
  const inbox = useQuery({ queryKey: ['assisted-interests', memberUserId], queryFn: () => interestsApi.readInbox(memberUserId) });
  const act = useMutation({ mutationFn: (input: { interestId: string; action: InterestAction }) => interestsApi.act(input.interestId, input.action, memberUserId), onSuccess: store });
  const send = useMutation({ mutationFn: (body: SendInterestRequest) => interestsApi.send(body, memberUserId), onSuccess: store });
  return { inbox, act, send, onAct: (interestId: string, action: InterestAction) => act.mutate({ interestId, action }) };
}
