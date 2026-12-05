import { useMutation } from '@tanstack/react-query';
import { shortlistListsApi, type ShortlistItemUpdateRequest } from '@matrimony/api-client';
import { diffSelection } from '../helpers/diffSelection';
import { useShortlistRefresh } from './useShortlistRefresh';

export function useShortlistItemChanges(itemId: string) {
  const refresh = useShortlistRefresh();
  const update = useMutation({ mutationFn: (body: ShortlistItemUpdateRequest) => shortlistListsApi.updateItem(itemId, body), onSuccess: refresh });
  const remove = useMutation({ mutationFn: () => shortlistListsApi.removeItem(itemId), onSuccess: refresh });
  const retag = useMutation({
    mutationFn: ({ previous, next }: { previous: string[]; next: string[] }) => applyTagChanges(itemId, previous, next),
    onSuccess: refresh,
  });
  return { update, remove, retag, error: update.error ?? remove.error ?? retag.error };
}

async function applyTagChanges(itemId: string, previous: string[], next: string[]) {
  const { added, removed } = diffSelection(previous, next);
  await Promise.all(added.map((tagId) => shortlistListsApi.assignTag(itemId, tagId)));
  await Promise.all(removed.map((tagId) => shortlistListsApi.unassignTag(itemId, tagId)));
}
