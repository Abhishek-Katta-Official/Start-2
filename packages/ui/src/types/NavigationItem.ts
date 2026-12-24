import type { NavigationAudience } from './NavigationAudience';

export interface NavigationItem {
  label: string;
  path: string;
  audience?: NavigationAudience;
  group?: string;
  matches?: readonly string[];
  unreadCount?: number;
}
