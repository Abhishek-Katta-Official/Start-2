import type { SearchFieldValue } from './SearchFieldValue';

export interface SearchFormValues {
  mode: string[];
  sort: string[];
  includeUnknown: boolean;
  fields: Record<string, SearchFieldValue>;
}
