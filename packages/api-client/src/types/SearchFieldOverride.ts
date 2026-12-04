export interface SearchFieldOverride {
  fieldCode: string;
  label?: string | null;
  helpText?: string | null;
  displayOrder?: number | null;
  visible?: boolean | null;
  enabled?: boolean | null;
  operators?: string[] | null;
  minValue?: number | null;
  maxValue?: number | null;
}
