import { useMutation, useQuery } from '@tanstack/react-query';
import { shortlistKeys, shortlistListsApi, type ShortlistListRequest } from '@matrimony/api-client';
import { useShortlistListActions } from './useShortlistListActions';
import { useShortlistRefresh } from './useShortlistRefresh';

export function useShortlistLists() {
  const refresh = useShortlistRefresh();
  const actions = useShortlistListActions();
  const lists = useQuery({ queryKey: shortlistKeys.lists(), queryFn: () => shortlistListsApi.list() });
  const create = useMutation({ mutationFn: (body: ShortlistListRequest) => shortlistListsApi.create(body), onSuccess: refresh });
  return { ...actions, lists, create, error: create.error ?? actions.error ?? lists.error };
}
