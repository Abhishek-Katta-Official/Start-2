import { useQuery, useQueryClient } from '@tanstack/react-query';
import { useState } from 'react';
import { nullWhenNotFound, type ProfileWorkspaceApi } from '@matrimony/api-client';
import { profileTabs } from '../constants/profileTabs';
import { useAsyncAction } from './useAsyncAction';

export function useProfileManagement(api: ProfileWorkspaceApi, cacheKey: string) {
  const client = useQueryClient();
  const profile = useQuery({ queryKey: ['profile-workspace', cacheKey], queryFn: () => api.read().catch(nullWhenNotFound) });
  const [tab, setTab] = useState<string>('Overview');
  const action = useAsyncAction();
  const run = (work: () => Promise<unknown>) => action.run(() => work().then(() => Promise.all([client.invalidateQueries({ queryKey: ['profile-workspace', cacheKey] }), client.invalidateQueries({ queryKey: ['profile'] })])).then(() => undefined));
  return { api, cacheKey, profile, tab, setTab, tabs: profileTabs, action, run };
}
