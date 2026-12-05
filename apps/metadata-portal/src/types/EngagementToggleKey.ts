import type { EngagementFormValues } from './forms/EngagementFormValues';

export type EngagementToggleKey = {
  [TKey in keyof EngagementFormValues]: EngagementFormValues[TKey] extends boolean ? TKey : never;
}[keyof EngagementFormValues];
