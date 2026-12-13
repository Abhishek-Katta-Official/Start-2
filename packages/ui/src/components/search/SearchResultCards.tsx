import type { SearchResultCardsProps } from '../../types/SearchResultCardsProps';
import { ResponsiveGrid } from '../layout/ResponsiveGrid';
import { SearchCandidateCard } from './SearchCandidateCard';

export function SearchResultCards({ candidates, renderActions, layout = 'rows' }: SearchResultCardsProps) {
  const cards = candidates.map((candidate) => (
    <SearchCandidateCard key={candidate.candidateUserId} candidate={candidate} layout={layout}>
      {renderActions?.(candidate)}
    </SearchCandidateCard>
  ));
  return layout === 'tiles' && cards.length > 0 ? <ResponsiveGrid>{cards}</ResponsiveGrid> : <>{cards}</>;
}
