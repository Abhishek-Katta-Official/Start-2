import type { DataTableRow } from './DataTableRow';

export interface DataTableProps {
  title: string;
  columns: readonly string[];
  rows: readonly DataTableRow[];
  emptyMessage?: string;
  hasStatusColumn?: boolean;
}
