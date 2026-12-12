import type { PrivacyFormValues } from '../types/forms/PrivacyFormValues';

export const isPrivacyFormChanged = (values: PrivacyFormValues, saved: PrivacyFormValues) =>
  (Object.keys(saved) as (keyof PrivacyFormValues)[]).some((field) => values[field] !== saved[field]);
