import { useState } from 'react';
import { defaultPreferenceProfiles, emptyAllocations } from '../constants/preferenceOptions';
import { useConfigurationEditor } from './useConfigurationEditor';

export function usePreferencesScreen() {
  const editor = useConfigurationEditor('preference-profiles', 'all', defaultPreferenceProfiles);
  const allocations = useConfigurationEditor('preference-allocations', 'all', emptyAllocations);
  const [selectedName, setSelectedName] = useState<string | null>(null);
  const profile = editor.value.profiles.find((item) => item.name === selectedName) ?? editor.value.profiles[0];
  return { editor, allocations, profile, select: setSelectedName };
}
