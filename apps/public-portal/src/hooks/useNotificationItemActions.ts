import { router, type Href } from 'expo-router';
import type { OverflowAction } from '@matrimony/ui';
import type { NotificationItemRowProps } from '../types/NotificationItemRowProps';

export function useNotificationItemActions({ view, changes }: NotificationItemRowProps) {
  const markRead = () => changes.markRead.mutate(view.id);
  const actions: OverflowAction[] = [
    ...(view.isUnread ? [{ label: 'Mark read', onPress: markRead }] : []),
    { label: 'Dismiss', onPress: () => changes.dismiss.mutate(view.id) },
  ];
  const open = () => {
    if (view.isUnread) markRead();
    if (view.route) router.push(view.route as Href);
  };
  return { actions, open };
}
