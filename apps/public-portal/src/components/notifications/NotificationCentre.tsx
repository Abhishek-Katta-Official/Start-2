import { useNotificationCentre } from '../../hooks/useNotificationCentre';
import { NotificationCentreBody } from './NotificationCentreBody';
import { NotificationCentreNotices } from './NotificationCentreNotices';
import { NotificationToolbar } from './NotificationToolbar';

export function NotificationCentre() {
  const centre = useNotificationCentre();
  return (
    <>
      <NotificationToolbar
        category={centre.category}
        unreadCount={centre.unreadCount}
        isMarkingAll={centre.changes.markAllRead.isPending}
        onChangeCategory={centre.changeCategory}
        onMarkAllRead={centre.markAllRead}
      />
      <NotificationCentreNotices changes={centre.changes} />
      <NotificationCentreBody centre={centre} />
    </>
  );
}
