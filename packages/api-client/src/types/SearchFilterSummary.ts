export interface SearchFilterSummary {
  fieldCode: string;
  label: string;
  operator: string;
  values: string[];
  from: number | null;
  to: number | null;
  includeUnknown: boolean;
  summary: string;
  isSystem: boolean;
}
