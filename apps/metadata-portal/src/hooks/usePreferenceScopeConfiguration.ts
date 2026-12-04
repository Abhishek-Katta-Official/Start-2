import { useQuery, useQueryClient } from '@tanstack/react-query';
import { preferenceConfigurationApi, type PreferenceFieldOverride } from '@matrimony/api-client';
import { useAsyncAction } from '@matrimony/ui';

export function usePreferenceScopeConfiguration(scope: string, scopeId: string | null) {
  const configuration = useQuery({ queryKey: ['preference-configuration', scope, scopeId], queryFn: () => preferenceConfigurationApi.readScope(scope, scopeId), enabled: scope === 'Platform' || Boolean(scopeId) });
  const change = useAsyncAction();
  const client = useQueryClient();
  const write = (overrides: PreferenceFieldOverride[], summary: string) => change.run(() => preferenceConfigurationApi.replaceScope(scope, scopeId, overrides, summary || undefined).then(() => client.invalidateQueries({ queryKey: ['preference-configuration'] })));
  return { configuration, change, write };
}
