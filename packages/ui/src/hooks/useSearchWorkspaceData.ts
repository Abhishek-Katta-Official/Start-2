import { useQuery, useQueryClient } from '@tanstack/react-query';
import type { SearchWorkspaceApi } from '@matrimony/api-client';
import { useAsyncAction } from './useAsyncAction';

export function useSearchWorkspaceData(api: SearchWorkspaceApi, cacheKey: string) {
  const client = useQueryClient();
  const filters = useQuery({ queryKey: ['search-workspace', cacheKey, 'filters'], queryFn: api.listFilters });
  const saved = useQuery({ queryKey: ['search-workspace', cacheKey, 'saved'], queryFn: api.listSaved });
  const history = useQuery({ queryKey: ['search-workspace', cacheKey, 'history'], queryFn: api.listHistory });
  const action = useAsyncAction();
  return { filters, saved, history, action, run: (work: () => Promise<unknown>) => action.run(() => work().then(() => client.invalidateQueries({ queryKey: ['search-workspace', cacheKey] }))) };
}
