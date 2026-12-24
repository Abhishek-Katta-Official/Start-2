import type { QuietHours } from '@matrimony/api-client';

export interface QuietHoursCardProps {
  quietHours: QuietHours;
  timeOptions: readonly string[];
  timeZoneOptions: readonly string[];
  suggestedTimeZone: string | null;
  onChange: (change: Partial<QuietHours>) => void;
}
