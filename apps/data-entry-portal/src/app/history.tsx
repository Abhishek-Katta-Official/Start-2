import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { DataTable, Notice, ScreenContainer, SegmentedTabs, countLabel, describeError } from '@matrimony/ui';
import { RequireStaff } from '../components/RequireStaff';
import { SelectedChange } from '../components/history/SelectedChange';
import { historyTabs } from '../constants/historyTabs';
import { useHistoryScreen } from '../hooks/useHistoryScreen';
import { historyColumns, mapHistoryRows } from '../mappers/historyRowMapper';

function ChangeHistory() {
  const view = useHistoryScreen();
  const context = { actors: view.actorContext, members: view.directory.entries };
  return (
    <ScreenContainer
      overline="Audit trail"
      title="Change history"
      subtitle="Every manual change to member records, with the old and new value. Branch admins can revert a change."
      aside={<SelectedChange change={view.selected} context={context} />}
    >
      <SegmentedTabs tabs={historyTabs} active={view.tab} onChange={view.setTab} />
      {view.query.history.error && <Notice tone="danger" title={describeError(view.query.history.error) ?? ''} />}
      {view.query.history.isPending ? (
        <ActivityIndicator color={colors.primary} />
      ) : (
        <DataTable title={countLabel(view.query.changes.length, 'change', 'changes')} columns={historyColumns} rows={mapHistoryRows(view.query.changes, context, view.select)} emptyMessage="No changes in this view yet." />
      )}
    </ScreenContainer>
  );
}

export default function HistoryScreen() {
  return (
    <RequireStaff>
      <ChangeHistory />
    </RequireStaff>
  );
}
