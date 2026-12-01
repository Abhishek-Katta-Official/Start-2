import { router } from 'expo-router';
import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { ActionRow, DataTable, Notice, ScreenContainer, SegmentedTabs, TextField, countLabel, describeError } from '@matrimony/ui';
import { RequireStaff } from '../../components/RequireStaff';
import { memberTabs } from '../../constants/memberTabs';
import { useMembersScreen } from '../../hooks/useMembersScreen';
import { mapMemberRows, memberColumns } from '../../mappers/memberRowMapper';

function MemberRecords() {
  const view = useMembersScreen();
  return view.directory.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : (
    <>
      <SegmentedTabs tabs={memberTabs} active={view.tab} onChange={view.setTab} />
      <TextField label="Find a member" value={view.search} onChangeText={view.setSearch} placeholder="Name or member code" />
      {view.directory.error && <Notice tone="danger" title={describeError(view.directory.error) ?? ''} />}
      <DataTable title={countLabel(view.entries.length, 'member', 'members')} columns={memberColumns} rows={mapMemberRows(view.entries)} emptyMessage="No members match this view." />
    </>
  );
}

export default function MembersScreen() {
  return (
    <ScreenContainer
      overline="All member records"
      title="Members"
      subtitle="Search every member, open the record and change any field."
      actions={<ActionRow actions={[{ label: 'Register walk-in', onPress: () => router.push('/register') }]} />}
    >
      <RequireStaff>
        <MemberRecords />
      </RequireStaff>
    </ScreenContainer>
  );
}
