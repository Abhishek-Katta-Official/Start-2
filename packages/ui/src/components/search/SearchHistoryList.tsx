import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { shortDate } from '../../formatting/shortDate';
import { mapFilterSummaries } from '../../mappers/candidateSearchMapper';
import type { CandidateSearchSectionProps } from '../../types/CandidateSearchSectionProps';
import { ActionRow } from '../actions/ActionRow';
import { FormCard } from '../layout/FormCard';
import { Notice } from '../feedback/Notice';

export function SearchHistoryList({ search }: CandidateSearchSectionProps) {
  const entries = search.history.data ?? [];
  return search.history.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : entries.length === 0 ? (
    <Notice tone="info" title="No searches in the last 90 days" />
  ) : (
    <>
      <ActionRow actions={[{ label: 'Clear history', variant: 'ghost', onPress: () => search.run(search.api.clearHistory) }]} />
      {entries.map((entry) => (
        <FormCard key={entry.id} title={`${entry.mode} search · ${entry.resultCount} results`} subtitle={`${shortDate(entry.executedOn)} · ${entry.source} · ${mapFilterSummaries(entry.filters)}`}>
          <ActionRow actions={[{ label: 'Remove', variant: 'ghost', onPress: () => search.run(() => search.api.removeHistory(entry.id)) }]} />
        </FormCard>
      ))}
    </>
  );
}
