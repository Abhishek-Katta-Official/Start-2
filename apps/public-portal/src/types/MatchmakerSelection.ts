import type { UseQueryResult } from '@tanstack/react-query';
import type { Matchmaker } from '@matrimony/api-client';

export interface MatchmakerSelection {
  matchmakers: UseQueryResult<Matchmaker[]>;
  selectedNames: string[];
  select: (names: string[]) => void;
  matchmaker: Matchmaker | undefined;
  isChosenFull: boolean;
}
