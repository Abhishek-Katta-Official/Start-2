import { useQuery } from '@tanstack/react-query';
import type { PreferenceManagement } from '../types/PreferenceManagement';

export function usePreferenceHistory(management: PreferenceManagement) {
  return useQuery({ queryKey: ['preference-workspace', management.cacheKey, 'history', management.preference.data?.revision], queryFn: management.api.listHistory });
}
