import { router, type Href } from 'expo-router';
import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { ActionRow, DataTable, Notice, ScreenContainer, countLabel, describeError } from '@matrimony/ui';
import { RequireStaff } from '../../components/RequireStaff';
import { MembershipFilters } from '../../components/memberships/MembershipFilters';
import { useMembershipSearch } from '../../hooks/useMembershipSearch';
import { mapMembershipRows, membershipColumns } from '../../mappers/membershipSearchMapper';

function MembershipList() {
  const search = useMembershipSearch();
  const result = search.results.data;
  return (
    <>
      <MembershipFilters search={search} />
      {search.results.error && <Notice tone="danger" title={describeError(search.results.error) ?? ''} message="You need the MEMBER.VIEW permission to search memberships." />}
      {search.results.isPending ? <ActivityIndicator color={colors.primary} /> : (
        <DataTable title={`${countLabel(result?.totalCount ?? 0, 'membership', 'memberships')} · page ${search.page}`} columns={membershipColumns} rows={mapMembershipRows(result?.items ?? [], search.names, (item) => router.push(`/memberships/${item.id}` as Href))} emptyMessage="No memberships match these filters." />
      )}
      <ActionRow actions={[
        ...(search.page > 1 ? [{ label: 'Previous page', onPress: () => search.setPage(search.page - 1), variant: 'ghost' as const }] : []),
        ...(result && search.page * result.pageSize < result.totalCount ? [{ label: 'Next page', onPress: () => search.setPage(search.page + 1), variant: 'secondary' as const }] : []),
      ]} />
    </>
  );
}

export default function MembershipsScreen() {
  return (
    <ScreenContainer
      overline="Member management"
      title="Memberships"
      subtitle="Member numbers, status, sources, branches and tags for your bureau."
      actions={<ActionRow actions={[{ label: 'Register walk-in', onPress: () => router.push('/register') }]} />}
    >
      <RequireStaff>
        <MembershipList />
      </RequireStaff>
    </ScreenContainer>
  );
}
