import type { ReactNode } from 'react';
import type { NavigationItem } from './NavigationItem';

export interface NavigationShellProps {
  title: string;
  items: readonly NavigationItem[];
  pathname: string;
  onNavigate: (path: string) => void;
  headerAccessory?: ReactNode;
  children: ReactNode;
}
