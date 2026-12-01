import { useState } from 'react';
import { memberTabs } from '../constants/memberTabs';
import { filterMembers } from '../helpers/filterMembers';
import { useMemberDirectory } from './useMemberDirectory';

export function useMembersScreen() {
  const directory = useMemberDirectory();
  const [tab, setTab] = useState<string>(memberTabs[0]);
  const [search, setSearch] = useState('');
  const entries = filterMembers(directory.entries, tab, search, directory.bureau.myMatchmaker?.id);
  return { directory, tab, setTab, search, setSearch, entries };
}
