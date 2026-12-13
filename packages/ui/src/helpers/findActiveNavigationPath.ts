import type { NavigationItem } from '../types/NavigationItem';

const isWithin = (prefix: string, pathname: string) => (prefix === '/' ? pathname === '/' : pathname === prefix || pathname.startsWith(`${prefix}/`));

export const findActiveNavigationPath = (items: readonly NavigationItem[], pathname: string): string | null =>
  items
    .flatMap((item) => [item.path, ...(item.matches ?? [])].filter((prefix) => isWithin(prefix, pathname)).map((prefix) => ({ path: item.path, length: prefix.length })))
    .sort((left, right) => right.length - left.length)[0]?.path ?? null;
