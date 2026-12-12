import type { SearchFilterSummary } from './SearchFilterSummary';

export interface SavedSearch {
  id: string;
  name: string;
  description: string | null;
  mode: string;
  filters: SearchFilterSummary[];
  sort: string;
  alertFrequency: string;
  status: 'Active' | 'Paused' | 'Archived';
  lastExecutedOn: string | null;
  lastResultCount: number | null;
  lastPreferenceVersion: number | null;
  lastAlertedOn: string | null;
  createdOn: string;
  excludeContacted: boolean;
}
