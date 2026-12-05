import type { EngagementFormValues } from './forms/EngagementFormValues';

export type EngagementNumberKey = {
  [TKey in keyof EngagementFormValues]: EngagementFormValues[TKey] extends string ? TKey : never;
}[keyof EngagementFormValues];
