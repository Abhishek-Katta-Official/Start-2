import type { UseQueryResult } from '@tanstack/react-query';
import type { Branch } from '@matrimony/api-client';

export interface BranchSelection {
  branches: UseQueryResult<Branch[]>;
  selectedNames: string[];
  select: (names: string[]) => void;
  branch: Branch | undefined;
}
