import type { ShortlistComparisonCandidate } from './ShortlistComparisonCandidate';
import type { ShortlistComparisonRow } from './ShortlistComparisonRow';

export interface ShortlistComparison {
  candidates: ShortlistComparisonCandidate[];
  rows: ShortlistComparisonRow[];
  maxCandidates: number;
}
