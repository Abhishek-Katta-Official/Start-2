import type { ReactNode } from 'react';
import type { NavigationItem } from './NavigationItem';

export interface NavigationShellProps {
  title: string;
  items: readonly NavigationItem[];
  activePath: string;
  onNavigate: (path: string) => void;
  children: ReactNode;
}
