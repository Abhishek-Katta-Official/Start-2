import type { Branch, Matchmaker } from '@matrimony/api-client';

export interface BureauDirectory {
  branches: Branch[];
  matchmakers: Matchmaker[];
  myMatchmaker: Matchmaker | null;
  defaultBranchId: string;
}
