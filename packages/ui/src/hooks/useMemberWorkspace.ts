import { useState } from 'react';
import { listMemberTabs } from '../mappers/memberWorkspaceMapper';
import { useMemberDetails } from './useMemberDetails';

export function useMemberWorkspace(memberId: string) {
  const details = useMemberDetails(memberId);
  const [tab, setTab] = useState('Overview');
  return { details, tab, setTab, tabs: listMemberTabs(details.data) };
}
