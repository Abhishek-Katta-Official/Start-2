import type { BranchHistoryItem } from './BranchHistoryItem';
import type { BranchOpening } from './BranchOpening';
import type { BranchRecord } from './BranchRecord';
import type { BranchStaffPerson } from './BranchStaffPerson';
import type { BranchWork } from './BranchWork';

export interface BranchDeskDetail {
  branch: BranchRecord;
  opening: BranchOpening;
  work: BranchWork[];
  staff: BranchStaffPerson[];
  history: BranchHistoryItem[];
  allowedActions: string[];
  canEdit: boolean;
}
