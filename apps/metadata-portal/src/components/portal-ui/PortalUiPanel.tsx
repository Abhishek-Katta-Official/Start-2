import type { PortalUiSettings } from '@matrimony/api-client';
import { ActionRow, Notice, SettingsPanel, describeError } from '@matrimony/ui';
import { emptyPortalUi } from '../../constants/emptyPortalUi';
import { configurationFooterActions } from '../../helpers/configurationFooterActions';
import { describeConfigurationState } from '../../helpers/describeConfigurationState';
import { useConfigurationEditor } from '../../hooks/useConfigurationEditor';
import type { PortalUiPanelProps } from '../../types/PortalUiPanelProps';
import { buildPortalUiRows } from './buildPortalUiRows';

export function PortalUiPanel({ portal }: PortalUiPanelProps) {
  const editor = useConfigurationEditor<PortalUiSettings>('portal-ui', portal.key, emptyPortalUi);
  return (
    <>
      {editor.actions.error && <Notice tone="danger" title={describeError(editor.actions.error) ?? ''} />}
      <SettingsPanel
        title={`${portal.name} Portal`}
        subtitle={describeConfigurationState(editor)}
        rows={buildPortalUiRows(portal, editor)}
        footer={<ActionRow actions={configurationFooterActions(editor)} />}
      />
    </>
  );
}
