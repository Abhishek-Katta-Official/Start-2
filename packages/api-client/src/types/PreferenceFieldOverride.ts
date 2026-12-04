export interface PreferenceFieldOverride {
  fieldCode: string;
  label?: string | null;
  helpText?: string | null;
  placeholder?: string | null;
  displayOrder?: number | null;
  visible?: boolean | null;
  enabled?: boolean | null;
  required?: boolean | null;
  searchable?: boolean | null;
  scorable?: boolean | null;
  modes?: string[] | null;
  operators?: string[] | null;
  defaultMode?: string | null;
  minValue?: number | null;
  maxValue?: number | null;
}
