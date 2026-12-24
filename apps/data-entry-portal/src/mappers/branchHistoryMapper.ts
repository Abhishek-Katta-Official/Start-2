import type { BranchHistoryItem } from '@matrimony/api-client';
import type { DataTableRow } from '@matrimony/ui';
import { formatWhen } from '../helpers/formatWhen';

export const branchHistoryColumns = ['What happened', 'When', 'Who', 'Reason'] as const;

export const mapBranchHistoryRows = (history: BranchHistoryItem[]): DataTableRow[] =>
  history.map((entry) => ({ key: entry.id, cells: [entry.title, formatWhen(entry.occurredOn), entry.actorName ?? 'The system', entry.reason ?? '—'] }));
