import type { PrivacyFormValues } from './forms/PrivacyFormValues';

export interface PrivacyChoiceGroupDefinition {
  field: keyof PrivacyFormValues;
  label: string;
  description: string;
  options: readonly string[];
}
