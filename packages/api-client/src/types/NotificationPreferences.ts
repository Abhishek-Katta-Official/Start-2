import type { NotificationChannel } from './NotificationChannel';
import type { NotificationPreference } from './NotificationPreference';
import type { QuietHours } from './QuietHours';

export interface NotificationPreferences {
  version: number;
  channels: NotificationChannel[];
  preferences: NotificationPreference[];
  quietHours: QuietHours;
  defaultQuietHours: QuietHours;
}
