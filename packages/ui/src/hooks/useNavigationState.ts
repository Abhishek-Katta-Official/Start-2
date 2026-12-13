import { useRef } from 'react';
import { useSession } from '@matrimony/api-client';
import { findActiveNavigationPath } from '../helpers/findActiveNavigationPath';
import { isNavigationItemVisible } from '../helpers/isNavigationItemVisible';
import type { NavigationItem } from '../types/NavigationItem';

export function useNavigationState(items: readonly NavigationItem[], pathname: string) {
  const session = useSession();
  const visible = items.filter((item) => isNavigationItemVisible(item, session?.user ?? null));
  const lastActivePath = useRef<string | null>(null);
  const isLastStillVisible = visible.some((item) => item.path === lastActivePath.current);
  lastActivePath.current = findActiveNavigationPath(visible, pathname) ?? (isLastStillVisible ? lastActivePath.current : null);
  return { items: visible, activePath: lastActivePath.current ?? '' };
}
