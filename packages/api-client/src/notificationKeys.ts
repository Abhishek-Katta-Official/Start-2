import type { NotificationListFilter } from './types/NotificationListFilter';

export const notificationKeys = {
  all: ['notifications'] as const,
  centre: () => [...notificationKeys.all, 'centre'] as const,
  mine: (filter: NotificationListFilter = {}) => [...notificationKeys.centre(), 'mine', filter] as const,
  unreadCount: () => [...notificationKeys.centre(), 'unread-count'] as const,
  item: (notificationId: string) => [...notificationKeys.centre(), 'item', notificationId] as const,
  preferences: () => [...notificationKeys.all, 'preferences'] as const,
};
