import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { ActionRow, DataTable, Notice, describeError } from '@matrimony/ui';
import { listBranchListActions } from '../../helpers/listBranchListActions';
import { openBranch } from '../../helpers/openBranch';
import { useBranchDesk } from '../../hooks/useBranchDesk';
import { branchColumns, mapBranchRows } from '../../mappers/branchRowMapper';

export function BranchList() {
  const { codes, branches, waitingCount } = useBranchDesk();
  return (
    <>
      <ActionRow actions={listBranchListActions(codes, waitingCount)} />
      {branches.isPending ? (
        <ActivityIndicator color={colors.primary} />
      ) : branches.isError ? (
        <Notice tone="danger" title={describeError(branches.error) ?? 'Branches could not load.'} />
      ) : (
        <DataTable title="Branches" columns={branchColumns} rows={mapBranchRows(branches.data, openBranch)} emptyMessage="You are not assigned to a branch yet." />
      )}
    </>
  );
}
