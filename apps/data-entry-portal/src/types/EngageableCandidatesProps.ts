import type { ProfileCard } from '@matrimony/api-client';
import type { CandidateSearch } from './CandidateSearch';

export interface EngageableCandidatesProps {
  search: CandidateSearch;
  candidates: ProfileCard[];
  onShortlist: (candidate: ProfileCard) => void;
  canSend: boolean;
  canShortlist: boolean;
  onSend: (candidate: ProfileCard) => void;
}
