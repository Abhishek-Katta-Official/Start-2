import type { SearchField } from './SearchField';
import type { SearchFieldOverride } from './SearchFieldOverride';

export interface SearchScopeConfiguration {
  scope: string;
  scopeId: string | null;
  revision: number;
  fields: SearchField[];
  overrides: SearchFieldOverride[];
}
