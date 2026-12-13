import type { NavigationItem } from './NavigationItem';

export interface SidebarLinkProps {
  item: NavigationItem;
  isActive: boolean;
  isCollapsed: boolean;
  monogram: string;
  onPress: () => void;
}
