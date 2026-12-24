import type { BranchAction } from '@matrimony/api-client';

export interface BranchActionCopy {
  action: BranchAction;
  label: string;
  needsReason: boolean;
  note: string;
}
