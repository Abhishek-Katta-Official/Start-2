import { apiUrl } from '../apiUrl';
import { toQueryString } from '../request/toQueryString';
import { requestJson } from '../requestJson';
import type { PreferenceConfiguration } from '../types/PreferenceConfiguration';
import type { PreferenceFieldOverride } from '../types/PreferenceFieldOverride';
import type { PreferenceScopeConfiguration } from '../types/PreferenceScopeConfiguration';
import type { PreferenceTemplate } from '../types/PreferenceTemplate';

const scopePath = (scope: string, scopeId: string | null) => apiUrl(`preferences/configuration/${scope}${scopeId ? `?scopeId=${scopeId}` : ''}`);

export const preferenceConfigurationApi = {
  readEffective: (tenantId?: string | null, branchId?: string | null) => {
    const query = toQueryString({ tenantId, branchId });
    return requestJson<PreferenceConfiguration>(apiUrl(query ? `preferences/configuration/fields?${query}` : 'preferences/configuration/fields'));
  },
  readScope: (scope: string, scopeId: string | null) => requestJson<PreferenceScopeConfiguration>(scopePath(scope, scopeId)),
  replaceScope: (scope: string, scopeId: string | null, fields: PreferenceFieldOverride[], summary?: string) =>
    requestJson<PreferenceScopeConfiguration>(scopePath(scope, scopeId), { method: 'PUT', body: JSON.stringify({ fields, summary }) }),
  listTemplates: () => requestJson<PreferenceTemplate[]>(apiUrl('preferences/templates')),
};
