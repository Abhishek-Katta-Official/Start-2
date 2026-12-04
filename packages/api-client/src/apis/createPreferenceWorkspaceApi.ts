import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { PartnerPreference } from '../types/PartnerPreference';
import type { PreferenceChange } from '../types/PreferenceChange';
import type { PreferenceConfiguration } from '../types/PreferenceConfiguration';
import type { PreferenceCriterionInput } from '../types/PreferenceCriterionInput';
import type { PreferenceSet } from '../types/PreferenceSet';
import type { PreferenceVersion } from '../types/PreferenceVersion';

const send = (method: string, body?: object) => ({ method, ...(body ? { body: JSON.stringify(body) } : {}) });

export const createPreferenceWorkspaceApi = (base: string) => {
  const url = (path = '') => apiUrl(`${base}${path}`);
  return {
    read: () => requestJson<PreferenceSet>(url()),
    create: (name?: string) => requestJson<PreferenceSet>(url(), send('POST', { name })),
    saveLegacy: (body: PartnerPreference) => requestJson<PreferenceSet>(url(), send('PUT', body)),
    saveCriteria: (criteria: PreferenceCriterionInput[], removedIds: string[] = []) => requestJson<PreferenceSet>(url('/criteria/bulk'), send('POST', { criteria, removedIds })),
    removeCriterion: (criterionId: string) => requestJson<PreferenceSet>(url(`/criteria/${criterionId}`), send('DELETE')),
    activate: (confirmExclusions = false) => requestJson<PreferenceSet>(url('/activate'), send('POST', { confirmExclusions })),
    pause: () => requestJson<PreferenceSet>(url('/pause'), send('POST', {})),
    archive: () => requestJson<PreferenceSet>(url('/archive'), send('POST', {})),
    restore: () => requestJson<PreferenceSet>(url('/restore'), send('POST', {})),
    confirm: () => requestJson<PreferenceSet>(url('/confirm'), send('POST')),
    listVersions: () => requestJson<PreferenceVersion[]>(url('/versions')),
    restoreVersion: (versionNumber: number) => requestJson<PreferenceSet>(url(`/versions/${versionNumber}/restore`), send('POST')),
    listHistory: () => requestJson<PreferenceChange[]>(url('/history')),
    readConfiguration: () => requestJson<PreferenceConfiguration>(url('/configuration')),
    applyTemplate: (templateId: string) => requestJson<PreferenceSet>(url(`/templates/${templateId}/apply`), send('POST')),
  };
};
