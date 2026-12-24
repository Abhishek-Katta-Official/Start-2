import type { NotificationCategory } from './NotificationCategory';
import type { NotificationChannel } from './NotificationChannel';

export interface NotificationPreference {
  category: NotificationCategory;
  channel: NotificationChannel;
  isEnabled: boolean;
  isLocked: boolean;
  isOnByDefault: boolean;
  needsConsent: boolean;
}
