import { usePreferenceVersions } from '../../hooks/usePreferenceVersions';
import { mapPreferenceVersionRows, preferenceVersionColumns } from '../../mappers/preferenceManagementMapper';
import type { PreferencePanelProps } from '../../types/PreferencePanelProps';
import { ActionRow } from '../actions/ActionRow';
import { DataTable } from '../display/DataTable';
import { Notice } from '../feedback/Notice';

export function PreferenceVersionsPanel({ management }: PreferencePanelProps) {
  const versions = usePreferenceVersions(management);
  const selected = versions.selected;
  return (
    <>
      <Notice tone="info" title="Every activation is a version" message="Restoring copies an older version into your draft. Activate it to use it again." />
      <DataTable title="Version history" columns={preferenceVersionColumns} rows={mapPreferenceVersionRows(versions.versions.data ?? [], versions.setSelected)} emptyMessage="No versions yet." />
      {selected && <ActionRow actions={[{ label: `Copy version ${selected.versionNumber} into the draft`, onPress: () => versions.restore(selected), variant: 'gold' }, { label: 'Cancel', onPress: () => versions.setSelected(null), variant: 'ghost' }]} />}
    </>
  );
}
