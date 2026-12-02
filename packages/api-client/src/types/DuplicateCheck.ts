import type { DuplicateCandidate } from './DuplicateCandidate';

export interface DuplicateCheck {
  hasPotentialDuplicates: boolean;
  candidates: DuplicateCandidate[];
}
