import { useMutation } from '@tanstack/react-query';
import { shortlistListsApi } from '@matrimony/api-client';
import { useShortlistRefresh } from './useShortlistRefresh';

export function useShortlistListActions() {
  const refresh = useShortlistRefresh();
  const archive = useMutation({ mutationFn: (id: string) => shortlistListsApi.archive(id), onSuccess: refresh });
  const restore = useMutation({ mutationFn: (id: string) => shortlistListsApi.restore(id), onSuccess: refresh });
  const remove = useMutation({ mutationFn: (id: string) => shortlistListsApi.remove(id), onSuccess: refresh });
  return { archive, restore, remove, error: archive.error ?? restore.error ?? remove.error };
}
