import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { SavedSearch } from '../types/SavedSearch';
import type { SavedSearchInput } from '../types/SavedSearchInput';
import type { SearchExecutionRequest } from '../types/SearchExecutionRequest';
import type { SearchField } from '../types/SearchField';
import type { SearchFieldOptions } from '../types/SearchFieldOptions';
import type { SearchHistoryEntry } from '../types/SearchHistoryEntry';
import type { SearchResult } from '../types/SearchResult';
import type { SearchValidation } from '../types/SearchValidation';

const send = (method: string, body?: object) => ({ method, ...(body ? { body: JSON.stringify(body) } : {}) });

export const createSearchWorkspaceApi = (base: string) => {
  const url = (path = '') => apiUrl(`${base}${path}`);
  return {
    listFilters: () => requestJson<SearchField[]>(url('/filters')),
    listOptions: (fieldCode: string) => requestJson<SearchFieldOptions>(url(`/filters/${encodeURIComponent(fieldCode)}/options`)),
    validate: (request: SearchExecutionRequest) => requestJson<SearchValidation>(url('/validate'), send('POST', request)),
    execute: (request: SearchExecutionRequest) => requestJson<SearchResult>(url('/execute'), send('POST', request)),
    listSaved: () => requestJson<SavedSearch[]>(url('/saved')),
    createSaved: (input: SavedSearchInput) => requestJson<SavedSearch>(url('/saved'), send('POST', input)),
    updateSaved: (savedSearchId: string, input: SavedSearchInput) => requestJson<SavedSearch>(url(`/saved/${savedSearchId}`), send('PUT', input)),
    archiveSaved: (savedSearchId: string) => requestJson<SavedSearch>(url(`/saved/${savedSearchId}`), send('DELETE')),
    pauseSaved: (savedSearchId: string) => requestJson<SavedSearch>(url(`/saved/${savedSearchId}/pause`), send('POST')),
    resumeSaved: (savedSearchId: string) => requestJson<SavedSearch>(url(`/saved/${savedSearchId}/resume`), send('POST')),
    executeSaved: (savedSearchId: string, page = 1) => requestJson<SearchResult>(url(`/saved/${savedSearchId}/execute`), send('POST', { page })),
    listHistory: () => requestJson<SearchHistoryEntry[]>(url('/history')),
    removeHistory: (executionId: string) => requestJson<void>(url(`/history/${executionId}`), send('DELETE')),
    clearHistory: () => requestJson<number>(url('/history'), send('DELETE')),
  };
};
