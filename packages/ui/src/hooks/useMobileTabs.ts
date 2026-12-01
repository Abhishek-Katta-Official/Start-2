import { useState } from 'react';
import { splitTabs } from '../helpers/splitTabs';
import type { NavigationItem } from '../types/NavigationItem';

export const morePath = '#more';

export function useMobileTabs(items: readonly NavigationItem[], activePath: string, onNavigate: (path: string) => void) {
  const [isMoreOpen, setIsMoreOpen] = useState(false);
  const { tabs, overflow } = splitTabs(items);
  const isMoreActive = overflow.some((item) => item.path === activePath);
  const press = (path: string) => (path === morePath ? setIsMoreOpen(!isMoreOpen) : (setIsMoreOpen(false), onNavigate(path)));
  return {
    overflow,
    isMoreOpen,
    press,
    tabs: [...tabs, ...(overflow.length ? [{ label: 'More', path: morePath }] : [])].map((item) => ({ ...item, isActive: item.path === activePath || (item.path === morePath && isMoreActive) })),
  };
}
