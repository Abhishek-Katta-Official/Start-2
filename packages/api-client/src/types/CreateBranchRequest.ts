import type { BranchDetailsRequest } from './BranchDetailsRequest';

export interface CreateBranchRequest extends BranchDetailsRequest {
  tenantId: string | null;
  code: string;
}
