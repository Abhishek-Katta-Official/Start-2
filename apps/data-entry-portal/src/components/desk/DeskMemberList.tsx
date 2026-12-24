import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { ActionRow, DataTable, Notice, SegmentedTabs, describeError } from '@matrimony/ui';
import { deskTabs } from '../../constants/deskTabs';
import { openDeskMember } from '../../helpers/openDeskMember';
import { openWorkload } from '../../helpers/openWorkload';
import { useDeskScreen } from '../../hooks/useDeskScreen';
import { deskColumns, mapDeskRows } from '../../mappers/deskMapper';

export function DeskMemberList() {
  const view = useDeskScreen();
  return (
    <>
      {view.canSeeAll && <ActionRow actions={[{ label: 'Workload', onPress: openWorkload, variant: 'secondary' }]} />}
      {view.canSeeAll && <SegmentedTabs tabs={deskTabs} active={view.tab} onChange={view.setTab} />}
      {view.members.isPending ? (
        <ActivityIndicator color={colors.primary} />
      ) : view.members.isError ? (
        <Notice tone="danger" title={describeError(view.members.error) ?? 'Members could not load.'} />
      ) : (
        <DataTable title={view.scope === 'all' ? 'All members' : 'My members'} columns={deskColumns} rows={mapDeskRows(view.members.data, openDeskMember)} emptyMessage="No members are assigned yet." hasStatusColumn={false} />
      )}
    </>
  );
}
