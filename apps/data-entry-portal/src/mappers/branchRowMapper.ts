import type { BranchDeskItem, BranchWork } from '@matrimony/api-client';
import { describeOpening, type DataTableRow } from '@matrimony/ui';
import { describeBranchStatus } from '../helpers/describeBranchStatus';
import { describeBranchKind } from './branchFormMapper';

export const branchColumns = ['Branch', 'Kind', 'Members', 'Matchmakers', 'Open moves', 'Today', 'Status'] as const;

export const readWork = (work: readonly BranchWork[], code: BranchWork['code']) => work.find((item) => item.code === code)?.count ?? 0;

export const mapBranchRows = (branches: BranchDeskItem[], onOpen: (branchId: string) => void): DataTableRow[] =>
  branches.map((branch) => ({
    key: branch.id,
    cells: [
      `${branch.name} (${branch.code})`,
      describeBranchKind(branch.kind),
      String(readWork(branch.work, 'members')),
      String(readWork(branch.work, 'matchmakers')),
      String(readWork(branch.work, 'moves')),
      branch.status === 'Active' ? describeOpening(branch.opening) : '—',
      describeBranchStatus(branch.status),
    ],
    onPress: () => onOpen(branch.id),
  }));
