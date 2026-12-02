import { useQuery } from '@tanstack/react-query';
import { useState } from 'react';
import type { ProfileVersion } from '@matrimony/api-client';
import type { ProfileManagement } from '../types/ProfileManagement';

export function useProfileVersions(management: ProfileManagement) {
  const versions = useQuery({ queryKey: ['profile-workspace', management.cacheKey, 'versions', management.profile.data?.versionNumber], queryFn: management.api.listVersions });
  const [selected, setSelected] = useState<ProfileVersion | null>(null);
  const restore = (version: ProfileVersion) => management.run(() => management.api.restoreVersion(version.versionNumber).then(() => setSelected(null)));
  return { versions, selected, setSelected, restore };
}
