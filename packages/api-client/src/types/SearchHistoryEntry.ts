import type { SearchFilterSummary } from './SearchFilterSummary';

export interface SearchHistoryEntry {
  id: string;
  mode: string;
  source: string;
  actorKind: string;
  filters: SearchFilterSummary[];
  sort: string;
  resultCount: number;
  durationMs: number;
  preferenceVersionNumber: number | null;
  configurationVersion: string;
  savedSearchId: string | null;
  executedOn: string;
}
