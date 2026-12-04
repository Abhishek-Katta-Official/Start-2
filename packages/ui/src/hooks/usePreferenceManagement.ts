import { useState } from 'react';
import type { PreferenceWorkspaceApi } from '@matrimony/api-client';
import { preferenceTabs } from '../constants/preferenceTabs';
import { runActivation } from '../helpers/runActivation';
import { usePreferenceWorkspace } from './usePreferenceWorkspace';

export function usePreferenceManagement(api: PreferenceWorkspaceApi, cacheKey: string) {
  const workspace = usePreferenceWorkspace(api, cacheKey);
  const [tab, setTab] = useState<string>('Overview');
  const [confirmation, setConfirmation] = useState<string[] | null>(null);
  const activate = (confirmExclusions: boolean) => workspace.run(() => runActivation(api, confirmExclusions, setConfirmation));
  return { ...workspace, api, cacheKey, tab, setTab, tabs: preferenceTabs, confirmation, activate };
}
