import type { NavigationItem } from '@matrimony/ui';
import { notificationsPath } from '../constants/notificationsPath';

export const mapUnreadNavigation = (items: readonly NavigationItem[], unreadCount: number): readonly NavigationItem[] =>
  items.map((item) => (item.path === notificationsPath ? { ...item, unreadCount } : item));
