import type { Branch, Matchmaker, MatchmakerRecord } from '@matrimony/api-client';

export interface BureauDirectory {
  branches: Branch[];
  matchmakers: Matchmaker[];
  myMatchmaker: MatchmakerRecord | null;
  defaultBranchId: string;
}
