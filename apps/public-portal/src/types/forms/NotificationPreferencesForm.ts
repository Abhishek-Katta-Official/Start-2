import type { QuietHours } from '@matrimony/api-client';

export interface NotificationPreferencesForm {
  choices: Record<string, boolean>;
  quietHours: QuietHours;
}
