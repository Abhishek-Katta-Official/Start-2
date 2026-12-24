import type { BranchOpening } from './BranchOpening';
import type { BranchWork } from './BranchWork';

export interface BranchDeskItem {
  id: string;
  tenantId: string;
  code: string;
  name: string;
  kind: string;
  city: string;
  status: string;
  opening: BranchOpening;
  work: BranchWork[];
}
