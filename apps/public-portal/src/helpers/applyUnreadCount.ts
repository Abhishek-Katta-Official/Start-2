import type { QueryClient } from '@tanstack/react-query';
import { notificationKeys, type NotificationUnreadCount } from '@matrimony/api-client';

export function applyUnreadCount(queryClient: QueryClient, unread: NotificationUnreadCount) {
  queryClient.setQueryData(notificationKeys.unreadCount(), unread);
  void queryClient.invalidateQueries({ queryKey: notificationKeys.centre() });
}
