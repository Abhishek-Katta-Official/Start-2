import type { ReactNode } from 'react';
import type { SearchCandidate } from '@matrimony/api-client';
import type { ProfileCardLayout } from './ProfileCardLayout';

export interface SearchResultCardsProps {
  candidates: readonly SearchCandidate[];
  renderActions?: (candidate: SearchCandidate) => ReactNode;
  layout?: ProfileCardLayout;
}
