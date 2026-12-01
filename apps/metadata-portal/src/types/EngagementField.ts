import type { EngagementFormValues } from './forms/EngagementFormValues';

export interface EngagementField {
  key: keyof EngagementFormValues;
  label: string;
}
