import type { NavigationItem } from './NavigationItem';

export interface MobileTabBarProps {
  items: readonly NavigationItem[];
  activePath: string;
  bottomInset: number;
  onNavigate: (path: string) => void;
}
