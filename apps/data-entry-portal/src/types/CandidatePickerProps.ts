import type { ProfileCard } from '@matrimony/api-client';
import type { CandidateSearch } from './CandidateSearch';

export interface CandidatePickerProps {
  search: CandidateSearch;
  candidates: ProfileCard[];
  onAdd: (candidate: ProfileCard) => void;
}
