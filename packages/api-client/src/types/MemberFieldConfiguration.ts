export interface MemberFieldConfiguration {
  propertyName: string;
  label: string;
  controlType: string;
  visible: boolean;
  editable: boolean;
  required: boolean;
  placeholder: string | null;
  helpText: string | null;
  optionsSource: string | null;
  displayOrder: number;
  permissionCode: string | null;
  isProtected: boolean;
}
