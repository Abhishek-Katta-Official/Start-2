import { useQuery, useQueryClient } from '@tanstack/react-query';
import { profileConfigurationApi, type ProfileFieldOverride } from '@matrimony/api-client';
import { useAsyncAction } from '@matrimony/ui';

export function useProfileScopeConfiguration(scope: string, scopeId: string | null) {
  const configuration = useQuery({ queryKey: ['profile-configuration', scope, scopeId], queryFn: () => profileConfigurationApi.readScope(scope, scopeId), enabled: scope === 'Platform' || Boolean(scopeId) });
  const change = useAsyncAction();
  const client = useQueryClient();
  const write = (overrides: ProfileFieldOverride[]) => change.run(() => profileConfigurationApi.replaceScope(scope, scopeId, overrides).then(() => client.invalidateQueries({ queryKey: ['profile-configuration'] })));
  return { configuration, change, write };
}
