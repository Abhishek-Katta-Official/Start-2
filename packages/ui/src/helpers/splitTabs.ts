import type { NavigationItem } from '../types/NavigationItem';

const maximumTabs = 5;

export const splitTabs = (items: readonly NavigationItem[]) =>
  items.length <= maximumTabs ? { tabs: items, overflow: [] } : { tabs: items.slice(0, maximumTabs - 1), overflow: items.slice(maximumTabs - 1) };
