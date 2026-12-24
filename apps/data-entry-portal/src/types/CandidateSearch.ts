import type { ProfileCard } from '@matrimony/api-client';

export interface CandidateSearch {
  text: string;
  setText: (text: string) => void;
  candidates: ProfileCard[];
  totalCount: number;
  error: Error | null;
}
