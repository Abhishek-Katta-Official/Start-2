import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { DataTable, ScreenContainer } from '@matrimony/ui';
import { RequirePlatformAdmin } from '../components/RequirePlatformAdmin';
import { NewRoleCard } from '../components/roles/NewRoleCard';
import { RoleEditor } from '../components/roles/RoleEditor';
import { useRolesScreen } from '../hooks/useRolesScreen';

function Roles() {
  const view = useRolesScreen();
  return (
    <ScreenContainer overline="Roles & access" title="Roles" subtitle="Roles group permissions. System roles can be renamed and re-scoped by permissions but never deleted." aside={<NewRoleCard view={view} />}>
      {view.roles.isPending ? (
        <ActivityIndicator color={colors.primary} />
      ) : (
        <DataTable
          title="Roles"
          columns={['Role', 'Code', 'Scope', 'Permissions', 'Status']}
          rows={(view.roles.data ?? []).map((role) => ({ key: role.id, cells: [role.name, role.code, role.scopeType, String(role.permissionCodes.length), role.isActive ? 'Active' : 'Disabled'], onPress: () => view.select(role.id) }))}
        />
      )}
      {view.selected && <RoleEditor key={view.selected.id + view.selected.permissionCodes.length} role={view.selected} permissions={view.permissions.data ?? []} />}
    </ScreenContainer>
  );
}

export default function RolesScreen() {
  return (
    <RequirePlatformAdmin>
      <Roles />
    </RequirePlatformAdmin>
  );
}
