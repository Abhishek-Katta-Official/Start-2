import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { DataTable, Notice, SegmentedTabs, describeError } from '@matrimony/ui';
import { branchMoveTabs } from '../../constants/branchMoveTabs';
import { useBranchMoves } from '../../hooks/useBranchMoves';
import { branchMoveColumns, mapBranchMoveRows } from '../../mappers/branchMoveMapper';
import { BranchMoveCard } from './BranchMoveCard';

export function BranchMoveList() {
  const { tab, setTab, isOpenOnly, moves } = useBranchMoves();
  return (
    <>
      <SegmentedTabs tabs={branchMoveTabs} active={tab} onChange={setTab} />
      {moves.isPending && <ActivityIndicator color={colors.primary} />}
      {moves.error && <Notice tone="danger" title={describeError(moves.error) ?? 'Moves could not load.'} />}
      {isOpenOnly && moves.data?.length === 0 && <Notice tone="success" title="Nothing is waiting" message="Ask to move a member from the Bureau tab of their membership." />}
      {isOpenOnly ? moves.data?.map((move) => <BranchMoveCard key={move.id} move={move} />) : <DataTable title="All moves" columns={branchMoveColumns} rows={mapBranchMoveRows(moves.data ?? [])} emptyMessage="No member has moved yet." />}
    </>
  );
}
