import type { NotificationCategory } from '@matrimony/api-client';

export interface NotificationToolbarProps {
  category: NotificationCategory | null;
  unreadCount: number;
  isMarkingAll: boolean;
  onChangeCategory: (category: NotificationCategory | null) => void;
  onMarkAllRead: () => void;
}
