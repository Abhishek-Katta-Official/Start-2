import type { NotificationPreference } from './NotificationPreference';

export interface NotificationPreferencesRequest {
  expectedVersion: number;
  preferences: Pick<NotificationPreference, 'category' | 'channel' | 'isEnabled'>[];
}
