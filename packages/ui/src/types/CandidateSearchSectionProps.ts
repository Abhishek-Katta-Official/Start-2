import type { ReactNode } from 'react';
import type { SearchCandidate } from '@matrimony/api-client';
import type { CandidateSearch } from './CandidateSearch';
import type { ProfileCardLayout } from './ProfileCardLayout';

export interface CandidateSearchSectionProps {
  search: CandidateSearch;
  renderActions?: (candidate: SearchCandidate) => ReactNode;
  resultLayout?: ProfileCardLayout;
}
