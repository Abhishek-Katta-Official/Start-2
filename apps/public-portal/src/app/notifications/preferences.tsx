import { ScreenContainer } from '@matrimony/ui';
import { NotificationSettings } from '../../components/notifications/NotificationSettings';
import { RequireSession } from '../../components/RequireSession';

export default function NotificationPreferencesScreen() {
  return (
    <ScreenContainer overline="Notifications" title="Notification settings" subtitle="Choose which alerts reach you, where and when.">
      <RequireSession>
        <NotificationSettings />
      </RequireSession>
    </ScreenContainer>
  );
}
