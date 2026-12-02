export interface ProfileFieldOverride {
  fieldCode: string;
  label: string | null;
  helpText: string | null;
  placeholder: string | null;
  displayOrder: number | null;
  visible: boolean | null;
  editable: boolean | null;
  required: boolean | null;
  publiclyVisible: boolean | null;
  searchable: boolean | null;
  minValue: number | null;
  maxValue: number | null;
  minLength: number | null;
  maxLength: number | null;
  pattern: string | null;
  updatedBy?: string | null;
  updatedOn?: string | null;
}
