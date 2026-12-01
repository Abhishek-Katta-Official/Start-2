import type { PortalUiSettings } from '@matrimony/api-client';
import type { NavigationItem } from '../types/NavigationItem';

const protectedPaths = ['/', '/portal-ui', '/sign-in'];

export const applyPortalUi = (items: readonly NavigationItem[], settings: Partial<PortalUiSettings> | null) =>
  items.filter((item) => protectedPaths.includes(item.path) || !(settings?.hiddenTabs ?? []).includes(item.label));
