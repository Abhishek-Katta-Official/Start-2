import { useState } from 'react';
import type { SearchWorkspaceApi } from '@matrimony/api-client';
import { searchOptions } from '../constants/searchOptions';
import { mapSavedSearchInput, mapSearchForm, mapSearchRequest } from '../mappers/candidateSearchMapper';
import { useFormState } from './useFormState';
import { useSearchExecution } from './useSearchExecution';
import { useSearchWorkspaceData } from './useSearchWorkspaceData';

export function useCandidateSearch(api: SearchWorkspaceApi, cacheKey: string) {
  const data = useSearchWorkspaceData(api, cacheKey);
  const execution = useSearchExecution();
  const form = useFormState(mapSearchForm());
  const [tab, setTab] = useState<string>('Search');
  const fields = (data.filters.data ?? []).filter((field) => field.isVisible && field.isEnabled && (!field.isAdvanced || form.values.mode[0] !== 'Basic'));
  return {
    ...data,
    api,
    execution,
    form,
    fields,
    tab,
    setTab,
    tabs: searchOptions.tabs,
    search: () => execution.run((page) => api.execute(mapSearchRequest(form.values, fields, page))),
    runSaved: (savedSearchId: string) => execution.run((page) => api.executeSaved(savedSearchId, page)).then(() => setTab('Search')),
    save: (name: string, alertFrequency: string) => data.run(() => api.createSaved(mapSavedSearchInput(form.values, fields, name, alertFrequency))),
    changeField: (code: string) => (value: (typeof form.values.fields)[string]) => form.bind('fields')({ ...form.values.fields, [code]: value }),
  };
}
