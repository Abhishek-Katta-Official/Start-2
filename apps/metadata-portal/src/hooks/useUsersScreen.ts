import { useState } from 'react';
import { defaultPreferenceProfiles, emptyAllocations } from '../constants/preferenceOptions';
import { userTabs } from '../constants/userTabs';
import { useConfigurationEditor } from './useConfigurationEditor';
import { useUserAdministration } from './useUserAdministration';
import { useUserDirectory } from './useUserDirectory';

export function useUsersScreen() {
  const directory = useUserDirectory();
  const allocations = useConfigurationEditor('preference-allocations', 'all', emptyAllocations);
  const profiles = useConfigurationEditor('preference-profiles', 'all', defaultPreferenceProfiles);
  const [tab, setTab] = useState<string>(userTabs[0]);
  const [selectedId, setSelectedId] = useState<string | null>(null);
  return { directory, allocations, profiles, administration: useUserAdministration(), tab, setTab, selected: directory.users.data?.find((user) => user.id === selectedId) ?? null, select: setSelectedId };
}
