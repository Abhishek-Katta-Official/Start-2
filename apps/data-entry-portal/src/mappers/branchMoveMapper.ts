import type { BranchMove } from '@matrimony/api-client';
import { shortDate, type DataTableRow } from '@matrimony/ui';

export const branchMoveColumns = ['Member', 'From', 'To', 'Asked', 'Answer', 'Status'] as const;

const statusLabels: Readonly<Record<string, string>> = { Requested: 'Waiting', Accepted: 'In progress', Completed: 'Done', RefusedByMember: 'Member stays' };

export const describeMoveStatus = (status: string) => statusLabels[status] ?? status;

const describeAnswer = (move: BranchMove) => [move.decidedByName, move.decisionNote].filter(Boolean).join(': ') || '—';

export const mapBranchMoveRows = (moves: BranchMove[]): DataTableRow[] =>
  moves.map((move) => ({
    key: move.id,
    cells: [move.memberName, move.fromBranchName, move.toBranchName, `${shortDate(move.requestedOn)}${move.requestedByName ? ` by ${move.requestedByName}` : ''}`, describeAnswer(move), describeMoveStatus(move.status)],
  }));
