import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { matchmakerDeskApi, matchmakerKeys } from '@matrimony/api-client';
import { deskTabs } from '../constants/deskTabs';
import { useMyPermissionCodes } from './useMyPermissionCodes';

export function useDeskScreen() {
  const canSeeAll = useMyPermissionCodes().includes('MATCHMAKER.ASSIGNMENT.VIEW');
  const [tab, setTab] = useState<string>(deskTabs[0]);
  const scope = canSeeAll && tab === deskTabs[1] ? 'all' : 'mine';
  const members = useQuery({ queryKey: matchmakerKeys.deskMembers(scope), queryFn: () => matchmakerDeskApi.listMembers(scope) });
  return { canSeeAll, tab, setTab, scope, members };
}
