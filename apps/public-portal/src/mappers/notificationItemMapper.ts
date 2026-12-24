import type { NotificationItem } from '@matrimony/api-client';
import { describeMoment } from '../helpers/describeMoment';
import { toNotificationRoute } from '../helpers/toNotificationRoute';
import type { NotificationItemView } from '../types/NotificationItemView';

export function mapNotificationItem(item: NotificationItem): NotificationItemView {
  return {
    id: item.id,
    title: item.title,
    body: item.body,
    time: describeMoment(item.occurredOn),
    isUnread: !item.isRead,
    countLabel: item.groupCount > 1 ? `${item.groupCount} alerts` : null,
    route: toNotificationRoute(item.deepLink),
  };
}
