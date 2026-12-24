import type { SavedSearch, SavedSearchInput, SearchCandidate, SearchExecutionRequest, SearchField, SearchFilterSummary } from '@matrimony/api-client';
import { interestStandingLabels } from '../constants/interestStandingLabels';
import { toExcludeContacted } from '../helpers/toExcludeContacted';
import { toSearchFilters } from '../helpers/toSearchFilters';
import type { SearchFormValues } from '../types/SearchFormValues';
import { mapVerifiedBadges } from './verifiedDetailMapper';

export const mapSearchForm = (): SearchFormValues => ({ mode: ['Basic'], sort: ['Recently updated'], includeUnknown: false, contacted: [], fields: {} });

export const mapSearchRequest = (values: SearchFormValues, fields: SearchField[], page = 1): SearchExecutionRequest => ({
  mode: values.mode[0],
  sort: values.sort[0],
  includeUnknown: values.includeUnknown,
  excludeContacted: toExcludeContacted(values.contacted),
  page,
  filters: values.mode[0] === 'Preference' ? [] : fields.flatMap((field) => toSearchFilters(field, values.fields[field.code])),
});

export const mapSavedSearchInput = (values: SearchFormValues, fields: SearchField[], name: string, alertFrequency: string): SavedSearchInput => ({
  ...mapSearchRequest(values, fields),
  name,
  alertFrequency,
});

export const mapCandidateMeta = (candidate: SearchCandidate) =>
  [candidate.age ? `${candidate.age} yrs` : null, candidate.heightCm ? `${candidate.heightCm} cm` : null, candidate.city, candidate.religion, candidate.education, candidate.occupation]
    .filter((part) => part)
    .join(' · ');

export const mapCandidateBadges = (candidate: SearchCandidate) =>
  [candidate.profileNumber, candidate.hasPhoto ? 'Photo' : null, ...mapVerifiedBadges(candidate.verifiedTypes), candidate.interestStatus && interestStandingLabels[candidate.interestStatus], candidate.profileStatus, candidate.memberStatus].filter((badge): badge is string => Boolean(badge));

export const mapFilterSummaries = (filters: SearchFilterSummary[]) => (filters.length === 0 ? 'No filters' : filters.map((filter) => (filter.isSystem ? `${filter.summary} (from your profile)` : filter.summary)).join(' · '));

export const mapSavedSearchSubtitle = (savedSearch: SavedSearch) =>
  `${savedSearch.mode} · ${savedSearch.status} · alerts ${savedSearch.alertFrequency.toLowerCase()} · ${mapFilterSummaries(savedSearch.filters)}`;
