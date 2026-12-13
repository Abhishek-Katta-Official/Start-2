import type { CurrentUser } from '@matrimony/api-client';
import type { NavigationAudience } from '../types/NavigationAudience';
import type { NavigationItem } from '../types/NavigationItem';

const audienceChecks: Record<NavigationAudience, (user: CurrentUser | null) => boolean> = {
  everyone: () => true,
  guest: (user) => !user,
  signedIn: (user) => !!user,
  staff: (user) => !!user?.isStaff,
  platformAdmin: (user) => user?.role === 'PlatformAdmin',
};

export const isNavigationItemVisible = (item: NavigationItem, user: CurrentUser | null) => audienceChecks[item.audience ?? 'everyone'](user);
