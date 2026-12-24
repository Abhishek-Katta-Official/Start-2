import type { NotificationChannel } from './NotificationChannel';
import type { NotificationPreference } from './NotificationPreference';

export interface NotificationPreferences {
  version: number;
  channels: NotificationChannel[];
  preferences: NotificationPreference[];
}
