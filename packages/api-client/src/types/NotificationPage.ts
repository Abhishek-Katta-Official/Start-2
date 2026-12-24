import type { NotificationItem } from './NotificationItem';

export interface NotificationPage {
  items: NotificationItem[];
  nextCursor: string | null;
  unreadCount: number;
}
