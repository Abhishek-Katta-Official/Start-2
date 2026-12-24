import { useState } from 'react';
import type { NotificationCategory } from '@matrimony/api-client';
import { mapNotificationItem } from '../mappers/notificationItemMapper';
import { useNotificationChanges } from './useNotificationChanges';
import { useNotificationList } from './useNotificationList';

export function useNotificationCentre() {
  const [category, setCategory] = useState<NotificationCategory | null>(null);
  const list = useNotificationList(category);
  const changes = useNotificationChanges();
  const items = list.data?.pages.flatMap((page) => page.items) ?? [];
  return {
    list,
    changes,
    category,
    views: items.map(mapNotificationItem),
    unreadCount: list.data?.pages[0]?.unreadCount ?? 0,
    changeCategory: (next: NotificationCategory | null) => (changes.markAllRead.reset(), setCategory(next)),
    markAllRead: () => changes.markAllRead.mutate({ category, upTo: items[0]?.occurredOn }),
  };
}
