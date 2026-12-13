import { useProfileVersions } from '../../hooks/useProfileVersions';
import { mapVersionRows, versionColumns } from '../../mappers/profileManagementMapper';
import type { ProfilePanelProps } from '../../types/ProfilePanelProps';
import { ActionRow } from '../actions/ActionRow';
import { DataTable } from '../display/DataTable';
import { Notice } from '../feedback/Notice';

export function ProfileVersionsPanel({ management }: ProfilePanelProps) {
  const versions = useProfileVersions(management);
  const selected = versions.selected;
  return (
    <>
      <Notice tone="info" title="Every saved change is a version" message="Restoring an older version saves it as a new version; nothing in between is deleted." />
      <DataTable title="Version history" columns={versionColumns} rows={mapVersionRows(versions.versions.data ?? [], versions.setSelected)} emptyMessage="No versions yet." />
      {selected && !selected.isCurrent && <ActionRow actions={[{ label: `Restore version ${selected.versionNumber}`, onPress: () => versions.restore(selected), variant: 'gold' }, { label: 'Cancel', onPress: () => versions.setSelected(null), variant: 'ghost' }]} />}
    </>
  );
}
