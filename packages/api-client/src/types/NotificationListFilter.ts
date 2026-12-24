import type { NotificationCategory } from './NotificationCategory';

export interface NotificationListFilter {
  category?: NotificationCategory | null;
  before?: string | null;
  limit?: number;
}
