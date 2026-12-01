import type { PermissionMatrixRow } from './PermissionMatrixRow';

export interface PermissionMatrixProps {
  title: string;
  legend: string;
  columns: readonly string[];
  rows: readonly PermissionMatrixRow[];
  onCycle: (rowKey: string, columnIndex: number) => void;
}
