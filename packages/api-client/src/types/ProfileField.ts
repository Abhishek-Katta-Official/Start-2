export interface ProfileField {
  code: string;
  section: string;
  kind: string;
  label: string;
  defaultLabel: string;
  helpText: string | null;
  placeholder: string | null;
  displayOrder: number;
  visible: boolean;
  editable: boolean;
  required: boolean;
  publiclyVisible: boolean;
  searchable: boolean;
  minValue: number | null;
  maxValue: number | null;
  minLength: number | null;
  maxLength: number | null;
  pattern: string | null;
  isSensitive: boolean;
  isProtected: boolean;
  allowsPublic: boolean;
  optionsSource: string | null;
}
