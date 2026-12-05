import type { ShortlistItemQuery, ShortlistTag } from '@matrimony/api-client';

export interface ShortlistFiltersProps {
  query: ShortlistItemQuery;
  tags: readonly ShortlistTag[];
  onChange: (key: keyof ShortlistItemQuery, value: string | null) => void;
}
