import { useState } from 'react';
import { ActionRow, Notice, PermissionMatrix, ScreenContainer, SegmentedTabs, describeError, humanize } from '@matrimony/ui';
import { RequirePlatformAdmin } from '../components/RequirePlatformAdmin';
import { usePermissionMatrix } from '../hooks/usePermissionMatrix';
import { editableRoles, mapMatrixRows, toggleMatrixCell } from '../mappers/permissionMatrixMapper';

function Permissions() {
  const view = usePermissionMatrix();
  const modules = [...new Set(view.permissions.map((permission) => permission.moduleCode))];
  const [module, setModule] = useState('IDENTITY');
  const roles = editableRoles(view.roles);
  return (
    <>
      <SegmentedTabs tabs={modules.map((item) => humanize(item.toLowerCase()))} active={humanize(module.toLowerCase())} onChange={(tab) => setModule(modules.find((item) => humanize(item.toLowerCase()) === tab) ?? module)} />
      <Notice tone={Object.keys(view.edits).length ? 'warning' : 'info'} title={Object.keys(view.edits).length ? `${Object.keys(view.edits).length} roles changed — save to apply` : 'Enforced by the API on every request'} message="Platform super admins always have every permission. ⚑ marks high-privilege permissions." />
      {view.save.error && <Notice tone="danger" title={describeError(view.save.error) ?? ''} />}
      <PermissionMatrix
        title={`${humanize(module.toLowerCase())} permissions`}
        legend="✓ granted by the role · — not granted. Tap a cell to change it."
        columns={roles.map((role) => role.name)}
        rows={mapMatrixRows(view.permissions.filter((permission) => permission.moduleCode === module), roles, view.edits)}
        onCycle={(code, index) => view.setEdits(toggleMatrixCell(roles, view.edits, code, index))}
      />
      <ActionRow actions={[{ label: view.save.isPending ? 'Saving…' : 'Save changes', onPress: () => view.save.mutate() }, { label: 'Discard', onPress: () => view.setEdits({}), variant: 'ghost' }]} />
    </>
  );
}

export default function PermissionsScreen() {
  return (
    <ScreenContainer overline="Roles & access" title="Permissions" subtitle="Which role can do what. Changes apply to every user with the role on their next request.">
      <RequirePlatformAdmin>
        <Permissions />
      </RequirePlatformAdmin>
    </ScreenContainer>
  );
}
