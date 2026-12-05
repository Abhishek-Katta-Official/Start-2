import { useState } from 'react';
import { useQuery } from '@tanstack/react-query';
import { shortlistKeys, shortlistListsApi, type ShortlistItemQuery } from '@matrimony/api-client';

export function useShortlistItems(shortlistId: string) {
  const [query, setQuery] = useState<ShortlistItemQuery>({ sort: 'Custom' });
  const items = useQuery({ queryKey: shortlistKeys.items(shortlistId, query), queryFn: () => shortlistListsApi.listItems(shortlistId, query) });
  const setFilter = (key: keyof ShortlistItemQuery, value: string | null) => setQuery((current) => ({ ...current, [key]: value, page: 1 }));
  return { items, query, setFilter };
}
