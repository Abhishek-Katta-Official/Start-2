import type { SearchCandidate } from './SearchCandidate';
import type { SearchFilterSummary } from './SearchFilterSummary';

export interface SearchResult {
  searchRequestId: string;
  mode: string;
  status: string;
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
  sort: string;
  results: SearchCandidate[];
  appliedFilters: SearchFilterSummary[];
  ignoredCriteria: string[];
  preferenceVersionNumber: number | null;
  isCompatibilityAvailable: boolean;
  configurationVersion: string;
  executedOn: string;
  durationMs: number;
  isContactedExcluded: boolean;
}
