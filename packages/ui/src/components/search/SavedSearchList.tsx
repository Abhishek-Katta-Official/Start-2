import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { mapSavedSearchSubtitle } from '../../mappers/candidateSearchMapper';
import type { CandidateSearchSectionProps } from '../../types/CandidateSearchSectionProps';
import { ActionRow } from '../actions/ActionRow';
import { FormCard } from '../layout/FormCard';
import { Notice } from '../feedback/Notice';

export function SavedSearchList({ search }: CandidateSearchSectionProps) {
  const open = (search.saved.data ?? []).filter((savedSearch) => savedSearch.status !== 'Archived');
  return search.saved.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : open.length === 0 ? (
    <Notice tone="info" title="No saved searches yet" message="Run a search, then save it to come back to it or get new-match alerts." />
  ) : (
    <>
      {open.map((savedSearch) => (
        <FormCard key={savedSearch.id} title={savedSearch.name} subtitle={mapSavedSearchSubtitle(savedSearch)}>
          <ActionRow
            actions={[
              { label: 'Run', onPress: () => search.runSaved(savedSearch.id) },
              savedSearch.status === 'Paused'
                ? { label: 'Resume alerts', variant: 'secondary', onPress: () => search.run(() => search.api.resumeSaved(savedSearch.id)) }
                : { label: 'Pause alerts', variant: 'secondary', onPress: () => search.run(() => search.api.pauseSaved(savedSearch.id)) },
              { label: 'Archive', variant: 'ghost', onPress: () => search.run(() => search.api.archiveSaved(savedSearch.id)) },
            ]}
          />
        </FormCard>
      ))}
    </>
  );
}
