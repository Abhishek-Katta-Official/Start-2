import type { SearchFilterInput } from './SearchFilterInput';

export interface SavedSearchInput {
  name: string;
  description?: string | null;
  mode?: string;
  filters?: SearchFilterInput[];
  sort?: string;
  alertFrequency?: string;
  includeUnknown?: boolean;
  excludeContacted?: boolean;
}
