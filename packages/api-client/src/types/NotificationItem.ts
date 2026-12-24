import type { NotificationCategory } from './NotificationCategory';

export interface NotificationItem {
  id: string;
  notificationNumber: string;
  typeCode: string;
  category: NotificationCategory;
  title: string;
  body: string;
  deepLink: string | null;
  groupCount: number;
  occurredOn: string;
  isRead: boolean;
  readOn: string | null;
}
