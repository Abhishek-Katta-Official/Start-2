import type { SearchFieldValue } from './SearchFieldValue';

export interface SearchFormValues {
  mode: string[];
  sort: string[];
  includeUnknown: boolean;
  contacted: string[];
  fields: Record<string, SearchFieldValue>;
}
