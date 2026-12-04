import type { SearchFilterSummary } from './SearchFilterSummary';
import type { SearchIssue } from './SearchIssue';

export interface SearchValidation {
  isValid: boolean;
  issues: SearchIssue[];
  appliedFilters: SearchFilterSummary[];
}
