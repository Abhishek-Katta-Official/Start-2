import { useQuery, useQueryClient } from '@tanstack/react-query';
import { nullWhenNotFound, type PreferenceWorkspaceApi } from '@matrimony/api-client';
import { useAsyncAction } from './useAsyncAction';

export function usePreferenceWorkspace(api: PreferenceWorkspaceApi, cacheKey: string) {
  const client = useQueryClient();
  const preference = useQuery({ queryKey: ['preference-workspace', cacheKey], queryFn: () => api.read().catch(nullWhenNotFound) });
  const configuration = useQuery({ queryKey: ['preference-workspace', cacheKey, 'configuration'], queryFn: api.readConfiguration });
  const action = useAsyncAction();
  const run = (work: () => Promise<unknown>) => action.run(() => work().then(() => Promise.all([client.invalidateQueries({ queryKey: ['preference-workspace', cacheKey] }), client.invalidateQueries({ queryKey: ['preferences'] })])).then(() => undefined));
  return { preference, configuration, action, run };
}
