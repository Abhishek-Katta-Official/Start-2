import { useQuery } from '@tanstack/react-query';
import { nullWhenNotFound, preferencesApi } from '@matrimony/api-client';

export function useMyPreferences() {
  return useQuery({ queryKey: ['preferences', 'me'], queryFn: () => preferencesApi.readMine().catch(nullWhenNotFound) });
}
