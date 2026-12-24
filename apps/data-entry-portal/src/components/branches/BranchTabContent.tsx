import { DataTable } from '@matrimony/ui';
import { branchHistoryColumns, mapBranchHistoryRows } from '../../mappers/branchHistoryMapper';
import type { BranchTabContentProps } from '../../types/BranchTabContentProps';
import { BranchDetailsForm } from './BranchDetailsForm';
import { BranchHoursEditor } from './BranchHoursEditor';
import { BranchPeople } from './BranchPeople';

export function BranchTabContent({ tab, detail }: BranchTabContentProps) {
  return tab === 'Opening hours' ? <BranchHoursEditor detail={detail} />
    : tab === 'People' ? <BranchPeople detail={detail} />
    : tab === 'History' ? <DataTable title="History" columns={branchHistoryColumns} rows={mapBranchHistoryRows(detail.history)} emptyMessage="Nothing has changed since the branch was set up." hasStatusColumn={false} />
    : <BranchDetailsForm detail={detail} />;
}
