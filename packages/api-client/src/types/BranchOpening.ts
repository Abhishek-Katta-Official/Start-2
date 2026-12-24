import type { BranchClosedDate } from './BranchClosedDate';
import type { BranchOpeningPeriod } from './BranchOpeningPeriod';

export interface BranchOpening {
  isOpen: boolean;
  changesOn: string | null;
  periods: BranchOpeningPeriod[];
  closedDates: BranchClosedDate[];
}
