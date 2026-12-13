import type { NavigationItem } from './NavigationItem';

export interface SidebarNavigationProps {
  title: string;
  items: readonly NavigationItem[];
  activePath: string;
  isCollapsed: boolean;
  topInset: number;
  toggleLabel: string;
  onToggle: () => void;
  onNavigate: (path: string) => void;
}
