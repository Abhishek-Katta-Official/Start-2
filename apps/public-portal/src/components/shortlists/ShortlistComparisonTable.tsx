import { DataTable } from '@matrimony/ui';
import { mapComparisonColumns, mapComparisonRows } from '../../mappers/shortlistComparisonMapper';
import type { ShortlistComparisonTableProps } from '../../types/ShortlistComparisonTableProps';

export function ShortlistComparisonTable({ comparison }: ShortlistComparisonTableProps) {
  return (
    <DataTable
      title="Side-by-side comparison"
      columns={mapComparisonColumns(comparison)}
      rows={mapComparisonRows(comparison)}
      emptyMessage="Choose at least two profiles to compare."
    />
  );
}
