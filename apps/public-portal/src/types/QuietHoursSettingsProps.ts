import type { QuietHours } from '@matrimony/api-client';

export interface QuietHoursSettingsProps {
  quietHours: QuietHours;
  savedTimeZone: string;
  onChange: (change: Partial<QuietHours>) => void;
}
