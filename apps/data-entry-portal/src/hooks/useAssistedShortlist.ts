import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query';
import { shortlistsApi, type Shortlist, type ShortlistEntryRequest } from '@matrimony/api-client';

export function useAssistedShortlist(memberUserId: string, isAllowed: boolean) {
  const queryClient = useQueryClient();
  const store = (shortlist: Shortlist) => queryClient.setQueryData(['assisted-shortlist', memberUserId], shortlist);
  const shortlist = useQuery({ queryKey: ['assisted-shortlist', memberUserId], queryFn: () => shortlistsApi.read(memberUserId), enabled: isAllowed });
  const add = useMutation({ mutationFn: (body: ShortlistEntryRequest) => shortlistsApi.add(body, memberUserId), onSuccess: store });
  const remove = useMutation({ mutationFn: (candidateUserId: string) => shortlistsApi.remove(candidateUserId, memberUserId), onSuccess: store });
  return { shortlist, add, remove };
}
