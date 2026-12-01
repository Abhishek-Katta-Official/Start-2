import { router, Slot, usePathname, type Href } from 'expo-router';
import { usePortalUi } from '@matrimony/api-client';
import { NavigationShell, PortalNotice, applyPortalUi, useRestoreSessionOnStart } from '@matrimony/ui';
import { navigationItems } from '../constants/navigationItems';

export function PortalShell() {
  useRestoreSessionOnStart();
  const pathname = usePathname();
  const portalUi = usePortalUi('data-entry');
  return (
    <NavigationShell
      title="Data Entry Portal"
      items={applyPortalUi(navigationItems, portalUi)}
      activePath={pathname}
      onNavigate={(path) => router.navigate(path as Href)}
    >
      <PortalNotice settings={portalUi} />
      <Slot />
    </NavigationShell>
  );
}
