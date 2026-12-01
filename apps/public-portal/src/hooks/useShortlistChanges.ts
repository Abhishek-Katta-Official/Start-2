import { useMutation, useQueryClient } from '@tanstack/react-query';
import { shortlistsApi, type Shortlist, type ShortlistEntryRequest } from '@matrimony/api-client';

export function useShortlistChanges() {
  const queryClient = useQueryClient();
  const store = (shortlist: Shortlist) => queryClient.setQueryData(['shortlist', 'me'], shortlist);
  const add = useMutation({ mutationFn: (body: ShortlistEntryRequest) => shortlistsApi.add(body), onSuccess: store });
  const remove = useMutation({ mutationFn: (candidateUserId: string) => shortlistsApi.remove(candidateUserId), onSuccess: store });
  return { add, remove };
}
