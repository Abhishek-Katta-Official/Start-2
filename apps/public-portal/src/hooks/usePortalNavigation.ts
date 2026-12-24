import { usePortalUi, useSession } from '@matrimony/api-client';
import { applyPortalUi } from '@matrimony/ui';
import { navigationItems } from '../constants/navigationItems';
import { notificationsPath } from '../constants/notificationsPath';
import { mapUnreadNavigation } from '../mappers/unreadNavigationMapper';
import { useNotificationUpdates } from './useNotificationUpdates';
import { useUnreadCount } from './useUnreadCount';

export function usePortalNavigation(portalUi: ReturnType<typeof usePortalUi>) {
  const isSignedIn = useSession() !== null;
  const items = applyPortalUi(navigationItems, portalUi);
  const hasBell = isSignedIn && items.some((item) => item.path === notificationsPath);
  const unreadCount = useUnreadCount(hasBell);
  useNotificationUpdates();
  return { items: mapUnreadNavigation(items, unreadCount), hasBell, unreadCount };
}
