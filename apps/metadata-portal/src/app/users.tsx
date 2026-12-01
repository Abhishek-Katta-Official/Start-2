import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { DataTable, ScreenContainer, SegmentedTabs, countLabel } from '@matrimony/ui';
import { RequirePlatformAdmin } from '../components/RequirePlatformAdmin';
import { UserDetailPanel } from '../components/users/UserDetailPanel';
import { userTabs } from '../constants/userTabs';
import { useUsersScreen } from '../hooks/useUsersScreen';
import { filterUsers, mapUserRows, userColumns } from '../mappers/userMapper';

function Users() {
  const view = useUsersScreen();
  const users = filterUsers(view.directory.users.data, view.tab);
  return (
    <ScreenContainer overline="User management" title="Users" subtitle="Find any member or staff user, change their role, lock or unlock sign-in and allocate a preference profile." aside={<UserDetailPanel view={view} />}>
      <SegmentedTabs tabs={userTabs} active={view.tab} onChange={view.setTab} />
      {view.directory.users.isPending ? (
        <ActivityIndicator color={colors.primary} />
      ) : (
        <DataTable title={countLabel(users.length, 'user', 'users')} columns={userColumns} rows={mapUserRows(users, view.directory.names, view.allocations.value, view.select)} />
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
