import type { BranchDetailsRequest } from './BranchDetailsRequest';

export interface UpdateBranchRequest extends BranchDetailsRequest {
  expectedRevision: number;
}
