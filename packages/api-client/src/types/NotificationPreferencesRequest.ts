import type { NotificationPreference } from './NotificationPreference';
import type { QuietHours } from './QuietHours';

export interface NotificationPreferencesRequest {
  expectedVersion: number;
  preferences: Pick<NotificationPreference, 'category' | 'channel' | 'isEnabled'>[];
  quietHours: QuietHours;
}
