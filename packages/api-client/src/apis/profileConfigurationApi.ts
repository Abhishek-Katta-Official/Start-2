import { apiUrl } from '../apiUrl';
import { toQueryString } from '../request/toQueryString';
import { requestJson } from '../requestJson';
import type { ProfileField } from '../types/ProfileField';
import type { ProfileFieldOverride } from '../types/ProfileFieldOverride';
import type { ProfileScopeConfiguration } from '../types/ProfileScopeConfiguration';

const withQuery = (path: string, query: string) => apiUrl(query ? `${path}?${query}` : path);

const scopePath = (scope: string, scopeId: string | null) => apiUrl(`profiles/configuration/${scope}${scopeId ? `?scopeId=${scopeId}` : ''}`);

export const profileConfigurationApi = {
  listEffective: (tenantId?: string | null, branchId?: string | null) =>
    requestJson<ProfileField[]>(withQuery('profiles/configuration/fields', toQueryString({ tenantId, branchId }))),
  readScope: (scope: string, scopeId: string | null) => requestJson<ProfileScopeConfiguration>(scopePath(scope, scopeId)),
  replaceScope: (scope: string, scopeId: string | null, fields: ProfileFieldOverride[]) =>
    requestJson<ProfileScopeConfiguration>(scopePath(scope, scopeId), { method: 'PUT', body: JSON.stringify({ fields }) }),
};
