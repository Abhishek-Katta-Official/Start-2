import { useQuery, useQueryClient } from '@tanstack/react-query';
import { searchConfigurationApi, type SearchFieldOverride } from '@matrimony/api-client';
import { useAsyncAction } from '@matrimony/ui';

export function useSearchScopeConfiguration(scope: string, scopeId: string | null) {
  const isReady = scope === 'Platform' || Boolean(scopeId);
  const configuration = useQuery({ queryKey: ['search-configuration', scope, scopeId], queryFn: () => searchConfigurationApi.readScope(scope, scopeId), enabled: isReady });
  const revisions = useQuery({ queryKey: ['search-configuration', scope, scopeId, 'revisions'], queryFn: () => searchConfigurationApi.listRevisions(scope, scopeId), enabled: isReady });
  const change = useAsyncAction();
  const client = useQueryClient();
  return { configuration, revisions, change, write: (overrides: SearchFieldOverride[]) => change.run(() => searchConfigurationApi.replaceScope(scope, scopeId, overrides).then(() => client.invalidateQueries({ queryKey: ['search-configuration'] }))) };
}
