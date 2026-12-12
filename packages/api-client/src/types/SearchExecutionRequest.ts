import type { SearchFilterInput } from './SearchFilterInput';

export interface SearchExecutionRequest {
  mode?: string;
  filters?: SearchFilterInput[];
  sort?: string;
  page?: number;
  pageSize?: number;
  includeUnknown?: boolean;
  excludeContacted?: boolean;
}
