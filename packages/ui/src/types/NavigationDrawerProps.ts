import type { NavigationItem } from './NavigationItem';

export interface NavigationDrawerProps {
  title: string;
  items: readonly NavigationItem[];
  activePath: string;
  topInset: number;
  onClose: () => void;
  onNavigate: (path: string) => void;
}
