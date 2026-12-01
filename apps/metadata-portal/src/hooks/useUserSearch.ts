import { useState } from 'react';
import { keepPreviousData, useQuery } from '@tanstack/react-query';
import { identityAdminApi } from '@matrimony/api-client';
import { userTabNames, userTabs } from '../constants/userTabs';

export function useUserSearch() {
  const [filter, setFilter] = useState({ tab: userTabNames[0], page: 1 });
  const [text, setText] = useState('');
  const users = useQuery({ queryKey: ['identity-users', filter, text], queryFn: () => identityAdminApi.searchUsers({ ...userTabs[filter.tab], text, page: filter.page, pageSize: 20 }), placeholderData: keepPreviousData });
  return { tab: filter.tab, page: filter.page, setTab: (tab: string) => setFilter({ tab, page: 1 }), setPage: (page: number) => setFilter({ ...filter, page }), text, setText, users };
}
