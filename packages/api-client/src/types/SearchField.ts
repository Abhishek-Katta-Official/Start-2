export interface SearchField {
  code: string;
  section: string;
  label: string;
  helpText: string | null;
  dataType: 'Lookup' | 'Number' | 'Boolean';
  operators: string[];
  defaultOperator: string;
  options: string[] | null;
  minValue: number | null;
  maxValue: number | null;
  displayOrder: number;
  isEnabled: boolean;
  isVisible: boolean;
  isAdvanced: boolean;
  isSensitive: boolean;
  isStaffOnly: boolean;
  requiresUpgrade: boolean;
  hasSuggestions: boolean;
  isLocked: boolean;
  lockedValues: string[] | null;
}
