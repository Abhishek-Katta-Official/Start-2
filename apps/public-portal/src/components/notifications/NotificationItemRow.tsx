import { NotificationItemCard } from '@matrimony/ui';
import { useNotificationItemActions } from '../../hooks/useNotificationItemActions';
import type { NotificationItemRowProps } from '../../types/NotificationItemRowProps';

export function NotificationItemRow({ view, changes }: NotificationItemRowProps) {
  const { actions, open } = useNotificationItemActions({ view, changes });
  return (
    <NotificationItemCard
      title={view.title}
      body={view.body}
      time={view.time}
      isUnread={view.isUnread}
      countLabel={view.countLabel}
      openLabel={view.route ? 'View' : null}
      actions={actions}
      onOpen={open}
    />
  );
}
