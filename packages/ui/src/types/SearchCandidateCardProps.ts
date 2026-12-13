import type { ReactNode } from 'react';
import type { SearchCandidate } from '@matrimony/api-client';
import type { ProfileCardLayout } from './ProfileCardLayout';

export interface SearchCandidateCardProps {
  candidate: SearchCandidate;
  children?: ReactNode;
  layout?: ProfileCardLayout;
}
