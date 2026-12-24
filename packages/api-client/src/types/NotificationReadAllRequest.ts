import type { NotificationCategory } from './NotificationCategory';

export interface NotificationReadAllRequest {
  upTo?: string | null;
  category?: NotificationCategory | null;
}
