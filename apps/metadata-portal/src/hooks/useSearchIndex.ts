import { useQuery, useQueryClient } from '@tanstack/react-query';
import { searchConfigurationApi } from '@matrimony/api-client';
import { useAsyncAction } from '@matrimony/ui';

export function useSearchIndex() {
  const health = useQuery({ queryKey: ['search-index-health'], queryFn: searchConfigurationApi.readIndexHealth });
  const rebuild = useAsyncAction();
  const client = useQueryClient();
  return { health, rebuild, start: () => rebuild.run(() => searchConfigurationApi.rebuildIndex().then(() => client.invalidateQueries({ queryKey: ['search-index-health'] }))) };
}
