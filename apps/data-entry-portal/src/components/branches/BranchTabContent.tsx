import { DataTable } from '@matrimony/ui';
import { branchHistoryColumns, mapBranchHistoryRows } from '../../mappers/branchHistoryMapper';
import type { BranchTabContentProps } from '../../types/BranchTabContentProps';
import { BranchEditor } from './BranchEditor';
import { BranchPeople } from './BranchPeople';

export function BranchTabContent({ tab, detail }: BranchTabContentProps) {
  return tab === 'People' ? <BranchPeople detail={detail} />
    : tab === 'History' ? <DataTable title="History" columns={branchHistoryColumns} rows={mapBranchHistoryRows(detail.history)} emptyMessage="Nothing has changed since the branch was set up." hasStatusColumn={false} />
    : <BranchEditor tab={tab} detail={detail} />;
}
