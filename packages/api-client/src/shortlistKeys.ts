import type { ShortlistItemQuery } from './types/ShortlistItemQuery';

export const shortlistKeys = {
  all: ['shortlists'] as const,
  lists: () => [...shortlistKeys.all, 'lists'] as const,
  list: (shortlistId: string) => [...shortlistKeys.all, 'list', shortlistId] as const,
  items: (shortlistId: string, query: ShortlistItemQuery) => [...shortlistKeys.list(shortlistId), 'items', query] as const,
  item: (itemId: string) => [...shortlistKeys.all, 'item', itemId] as const,
  notes: (itemId: string) => [...shortlistKeys.item(itemId), 'notes'] as const,
  activity: (itemId: string) => [...shortlistKeys.item(itemId), 'activity'] as const,
  tags: () => [...shortlistKeys.all, 'tags'] as const,
  reminders: (includeClosed: boolean) => [...shortlistKeys.all, 'reminders', includeClosed] as const,
  comparison: (itemIds: readonly string[]) => [...shortlistKeys.all, 'comparison', ...itemIds] as const,
};
