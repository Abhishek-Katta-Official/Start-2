import { usePreferenceHistory } from '../../hooks/usePreferenceHistory';
import { mapPreferenceHistoryRows, preferenceHistoryColumns } from '../../mappers/preferenceManagementMapper';
import type { PreferencePanelProps } from '../../types/PreferencePanelProps';
import { DataTable } from '../display/DataTable';

export function PreferenceHistoryPanel({ management }: PreferencePanelProps) {
  const history = usePreferenceHistory(management);
  return <DataTable title="Change history" columns={preferenceHistoryColumns} rows={mapPreferenceHistoryRows(history.data ?? [])} emptyMessage="No changes yet." hasStatusColumn={false} />;
}
