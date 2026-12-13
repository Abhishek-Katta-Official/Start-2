import { countLabel } from '../../formatting/countLabel';
import { mapFilterSummaries } from '../../mappers/candidateSearchMapper';
import type { CandidateSearchSectionProps } from '../../types/CandidateSearchSectionProps';
import { ActionRow } from '../actions/ActionRow';
import { Notice } from '../feedback/Notice';
import { SearchCandidateCard } from './SearchCandidateCard';

export function SearchResultList({ search, renderActions }: CandidateSearchSectionProps) {
  const result = search.execution.result;
  return result ? (
    <>
      <Notice tone="info" title={countLabel(result.totalCount, 'profile found', 'profiles found')} message={mapFilterSummaries(result.appliedFilters)} />
      {result.isContactedExcluded && <Notice tone="info" title="Profiles you've already contacted are hidden" message={result.totalCount === 0 ? 'Choose Show under the filters to see profiles you have contacted.' : 'Choose Show under the filters to see them again.'} />}
      {result.ignoredCriteria.length > 0 && <Notice tone="warning" title="Some preferences could not be searched" items={result.ignoredCriteria} />}
      {!result.isCompatibilityAvailable && result.sort === 'Compatibility' && <Notice tone="warning" title="Compatibility scores are unavailable right now" />}
      {result.results.map((candidate) => (
        <SearchCandidateCard key={candidate.candidateUserId} candidate={candidate}>
          {renderActions?.(candidate)}
        </SearchCandidateCard>
      ))}
      {result.totalPages > 1 && (
        <ActionRow
          actions={[
            ...(result.page > 1 ? [{ label: 'Previous page', variant: 'ghost' as const, onPress: () => search.execution.goToPage(result.page - 1) }] : []),
            ...(result.page < result.totalPages ? [{ label: `Next page (${result.page + 1} of ${result.totalPages})`, variant: 'secondary' as const, onPress: () => search.execution.goToPage(result.page + 1) }] : []),
          ]}
        />
      )}
    </>
  ) : null;
}
