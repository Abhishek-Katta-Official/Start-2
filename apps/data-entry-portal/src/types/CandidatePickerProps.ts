import type { ProfileCard } from '@matrimony/api-client';

export interface CandidatePickerProps {
  candidates: ProfileCard[];
  onAdd: (candidate: ProfileCard) => void;
}
