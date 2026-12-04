import { apiUrl } from '../apiUrl';
import { toQueryString } from '../request/toQueryString';
import { requestJson } from '../requestJson';
import type { SearchConfigurationRevision } from '../types/SearchConfigurationRevision';
import type { SearchField } from '../types/SearchField';
import type { SearchFieldOverride } from '../types/SearchFieldOverride';
import type { SearchIndexHealth } from '../types/SearchIndexHealth';
import type { SearchIndexRebuild } from '../types/SearchIndexRebuild';
import type { SearchScopeConfiguration } from '../types/SearchScopeConfiguration';

const scopePath = (scope: string, scopeId: string | null, suffix = '') => apiUrl(`search/configuration/${scope}${suffix}${scopeId ? `?scopeId=${scopeId}` : ''}`);

export const searchConfigurationApi = {
  listFields: (tenantId?: string | null, branchId?: string | null) => requestJson<SearchField[]>(apiUrl(`search/configuration/fields?${toQueryString({ tenantId, branchId })}`)),
  readScope: (scope: string, scopeId: string | null) => requestJson<SearchScopeConfiguration>(scopePath(scope, scopeId)),
  replaceScope: (scope: string, scopeId: string | null, overrides: SearchFieldOverride[]) =>
    requestJson<SearchScopeConfiguration>(scopePath(scope, scopeId), { method: 'PUT', body: JSON.stringify({ overrides }) }),
  listRevisions: (scope: string, scopeId: string | null) => requestJson<SearchConfigurationRevision[]>(scopePath(scope, scopeId, '/revisions')),
  readIndexHealth: () => requestJson<SearchIndexHealth>(apiUrl('search/index/health')),
  rebuildIndex: () => requestJson<SearchIndexRebuild>(apiUrl('search/index/rebuild'), { method: 'POST' }),
};
