export interface MemberFieldSetting {
  scope: string;
  scopeId: string | null;
  propertyName: string;
  label: string | null;
  helpText: string | null;
  placeholder: string | null;
  displayOrder: number | null;
  visible: boolean | null;
  editable: boolean | null;
  required: boolean | null;
}
