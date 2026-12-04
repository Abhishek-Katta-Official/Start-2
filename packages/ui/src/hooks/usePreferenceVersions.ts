import { useQuery } from '@tanstack/react-query';
import { useState } from 'react';
import type { PreferenceVersion } from '@matrimony/api-client';
import type { PreferenceManagement } from '../types/PreferenceManagement';

export function usePreferenceVersions(management: PreferenceManagement) {
  const versions = useQuery({ queryKey: ['preference-workspace', management.cacheKey, 'versions', management.preference.data?.currentVersionNumber], queryFn: management.api.listVersions });
  const [selected, setSelected] = useState<PreferenceVersion | null>(null);
  const restore = (version: PreferenceVersion) => management.run(() => management.api.restoreVersion(version.versionNumber).then(() => setSelected(null)));
  return { versions, selected, setSelected, restore };
}
