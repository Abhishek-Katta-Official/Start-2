import type { ReactNode } from 'react';
import type { SearchCandidate } from '@matrimony/api-client';
import type { CandidateSearch } from './CandidateSearch';

export interface CandidateSearchSectionProps {
  search: CandidateSearch;
  renderActions?: (candidate: SearchCandidate) => ReactNode;
}
