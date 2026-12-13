import type { NavigationGroup } from '../types/NavigationGroup';
import type { NavigationItem } from '../types/NavigationItem';

const appendItem = (groups: NavigationGroup[], item: NavigationItem): NavigationGroup[] =>
  groups.length > 0 && groups[groups.length - 1].name === (item.group ?? '')
    ? [...groups.slice(0, -1), { ...groups[groups.length - 1], items: [...groups[groups.length - 1].items, item] }]
    : [...groups, { name: item.group ?? '', items: [item] }];

export const groupNavigationItems = (items: readonly NavigationItem[]) => items.reduce<NavigationGroup[]>(appendItem, []);
