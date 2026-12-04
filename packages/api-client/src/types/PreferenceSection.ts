export interface PreferenceSection {
  code: string;
  label: string;
  weight: number;
  isRequiredForCompletion: boolean;
  displayOrder: number;
}
