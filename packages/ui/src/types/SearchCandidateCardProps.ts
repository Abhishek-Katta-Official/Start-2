import type { ReactNode } from 'react';
import type { SearchCandidate } from '@matrimony/api-client';

export interface SearchCandidateCardProps {
  candidate: SearchCandidate;
  children?: ReactNode;
}
