import { ScreenContainer } from '@matrimony/ui';
import { NotificationCentre } from '../../components/notifications/NotificationCentre';
import { RequireSession } from '../../components/RequireSession';

export default function NotificationsScreen() {
  return (
    <ScreenContainer title="Notifications" subtitle="See what happened and act on it.">
      <RequireSession>
        <NotificationCentre />
      </RequireSession>
    </ScreenContainer>
  );
}
