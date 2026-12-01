import { ActionRow, Notice, PermissionMatrix, describeError } from '@matrimony/ui';
import { permissionLegend } from '../../constants/permissionAreas';
import { configurationFooterActions } from '../../helpers/configurationFooterActions';
import { describeConfigurationState } from '../../helpers/describeConfigurationState';
import { useConfigurationEditor } from '../../hooks/useConfigurationEditor';
import { cyclePermission, defaultPermissionValues, mapPermissionRows } from '../../mappers/permissionMapper';
import type { PermissionAreaPanelProps } from '../../types/PermissionAreaPanelProps';
import type { PermissionValues } from '../../types/config/PermissionValues';

export function PermissionAreaPanel({ area }: PermissionAreaPanelProps) {
  const editor = useConfigurationEditor<PermissionValues>('permissions', area.key, defaultPermissionValues(area));
  return (
    <>
      <Notice tone={editor.isDirty ? 'warning' : 'info'} title={describeConfigurationState(editor)} message="Enforced by the API today: staff-only portals, platform-admin-only Metadata Portal and revert for branch and platform admins. The other cells are saved for the permission-based policies." />
      {editor.actions.error && <Notice tone="danger" title={describeError(editor.actions.error) ?? ''} />}
      <PermissionMatrix
        title={`${area.name} permissions`}
        legend={permissionLegend}
        columns={area.roles}
        rows={mapPermissionRows(area, editor.value)}
        onCycle={(rowKey, columnIndex) => editor.setValue(cyclePermission(editor.value, rowKey, columnIndex))}
      />
      <ActionRow actions={configurationFooterActions(editor)} />
    </>
  );
}
