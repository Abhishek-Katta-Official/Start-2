import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { useCandidateSearch } from '../../hooks/useCandidateSearch';
import type { CandidateSearchPanelProps } from '../../types/CandidateSearchPanelProps';
import { searchErrorCodes } from '../../constants/searchErrorCodes';
import { ActionRow } from '../actions/ActionRow';
import { ChangeError } from '../members/ChangeError';
import { SegmentedTabs } from '../navigation/SegmentedTabs';
import { SkinTransition } from '../skin/SkinTransition';
import { SavedSearchList } from './SavedSearchList';
import { SaveSearchForm } from './SaveSearchForm';
import { SearchFilterForm } from './SearchFilterForm';
import { SearchHistoryList } from './SearchHistoryList';
import { SearchResultList } from './SearchResultList';

export function CandidateSearchPanel({ api, cacheKey, renderActions, onOpenProfile, resultLayout }: CandidateSearchPanelProps) {
  const search = useCandidateSearch(api, cacheKey);
  return search.filters.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : (
    <>
      <ChangeError error={search.filters.error ? search.filters.error.message : null} />
      <SegmentedTabs tabs={search.tabs} active={search.tab} onChange={search.setTab} />
      <ChangeError error={search.execution.action.error ?? search.action.error} />
      {search.execution.errorCode === searchErrorCodes.genderRequired && onOpenProfile && <ActionRow actions={[{ label: 'Add your gender to your profile', onPress: onOpenProfile }]} />}
      <SkinTransition transitionKey={search.tab} variant="tab">
        {search.tab === 'Search' ? (
          <>
            <SearchFilterForm search={search} />
            <SearchResultList search={search} renderActions={renderActions} resultLayout={resultLayout} />
            <SaveSearchForm onSave={search.save} />
          </>
        ) : search.tab === 'Saved' ? (
          <SavedSearchList search={search} />
        ) : (
          <SearchHistoryList search={search} />
        )}
      </SkinTransition>
    </>
  );
}
