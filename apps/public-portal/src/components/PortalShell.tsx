import { router, Slot, usePathname, type Href } from 'expo-router';
import { usePortalUi } from '@matrimony/api-client';
import { NavigationShell, NotificationBell, PortalNotice, useRestoreSessionOnStart } from '@matrimony/ui';
import { notificationsPath } from '../constants/notificationsPath';
import { usePortalNavigation } from '../hooks/usePortalNavigation';

export function PortalShell() {
  useRestoreSessionOnStart();
  const pathname = usePathname();
  const portalUi = usePortalUi('public');
  const navigation = usePortalNavigation(portalUi);
  return (
    <NavigationShell
      title="Public Portal"
      items={navigation.items}
      pathname={pathname}
      onNavigate={(path) => router.navigate(path as Href)}
      headerAccessory={navigation.hasBell ? <NotificationBell unreadCount={navigation.unreadCount} onPress={() => router.navigate(notificationsPath as Href)} /> : null}
    >
      <PortalNotice settings={portalUi} />
      <Slot />
    </NavigationShell>
  );
}
