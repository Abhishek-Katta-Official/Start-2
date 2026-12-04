import type { SearchResult } from '@matrimony/api-client';

export interface SearchRunState {
  result: SearchResult;
  load: (page: number) => Promise<SearchResult>;
}
