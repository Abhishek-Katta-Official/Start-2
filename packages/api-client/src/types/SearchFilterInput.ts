export interface SearchFilterInput {
  fieldCode: string;
  operator?: string;
  values?: string[];
  from?: number | null;
  to?: number | null;
  includeUnknown?: boolean;
}
