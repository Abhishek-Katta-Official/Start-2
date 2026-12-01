import { useState } from 'react';
import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { ActionRow, DataTable, FormCard, ScreenContainer, SegmentedTabs, TextField, countLabel } from '@matrimony/ui';
import { RequirePlatformAdmin } from '../components/RequirePlatformAdmin';
import { UserDetailPanel } from '../components/users/UserDetailPanel';
import { userTabNames } from '../constants/userTabs';
import { useUserSearch } from '../hooks/useUserSearch';
import { mapUserRows, userColumns } from '../mappers/userRowMapper';

function Users() {
  const search = useUserSearch();
  const [selectedId, setSelectedId] = useState<string | null>(null);
  const page = search.users.data;
  return (
    <ScreenContainer
      overline="User management"
      title="Users"
      subtitle="Find any member or staff user, manage their account status, roles, permission overrides, bureau access and sessions."
      aside={selectedId ? <UserDetailPanel key={selectedId} userId={selectedId} /> : <FormCard title="Selected user" subtitle="Choose a user in the list to manage them." />}
    >
      <SegmentedTabs tabs={userTabNames} active={search.tab} onChange={search.setTab} />
      <TextField label="Search" value={search.text} onChangeText={search.setText} placeholder="Name, email, phone or public ID" />
      {!page ? <ActivityIndicator color={colors.primary} /> : <DataTable title={countLabel(page.totalCount, 'user', 'users')} columns={userColumns} rows={mapUserRows(page.items, setSelectedId)} />}
      {page && page.totalCount > page.pageSize && (
        <ActionRow actions={[
          { label: 'Previous', onPress: () => search.setPage(Math.max(1, search.page - 1)), variant: 'secondary' },
          { label: `Page ${page.page} of ${Math.ceil(page.totalCount / page.pageSize)} · Next`, onPress: () => search.setPage(Math.min(Math.ceil(page.totalCount / page.pageSize), search.page + 1)), variant: 'secondary' },
        ]} />
      )}
    </ScreenContainer>
  );
}

export default function UsersScreen() {
  return (
    <RequirePlatformAdmin>
      <Users />
    </RequirePlatformAdmin>
  );
}
