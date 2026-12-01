export interface DataTableRow {
  key: string;
  cells: readonly string[];
  onPress?: () => void;
}
