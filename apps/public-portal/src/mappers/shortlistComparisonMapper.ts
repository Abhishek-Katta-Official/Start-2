import type { ShortlistComparison } from '@matrimony/api-client';
import type { DataTableRow } from '@matrimony/ui';

export const mapComparisonColumns = (comparison: ShortlistComparison): string[] => [
  'Field',
  ...comparison.candidates.map((candidate) => candidate.displayName),
];

export const mapComparisonRows = (comparison: ShortlistComparison): DataTableRow[] =>
  comparison.rows.map((row) => ({ key: row.fieldCode, cells: [row.label, ...row.values] }));
