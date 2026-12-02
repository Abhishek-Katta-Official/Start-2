import { useQuery } from '@tanstack/react-query';
import type { ProfileManagement } from '../types/ProfileManagement';

export function useProfilePreview(management: ProfileManagement) {
  return useQuery({ queryKey: ['profile-workspace', management.cacheKey, 'preview', management.profile.data?.versionNumber], queryFn: management.api.preview });
}
