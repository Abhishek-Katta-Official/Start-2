import type { BranchClosedDate } from './BranchClosedDate';
import type { BranchOpeningPeriod } from './BranchOpeningPeriod';

export interface SaveBranchHoursRequest {
  periods: BranchOpeningPeriod[];
  closedDates: BranchClosedDate[];
  expectedRevision: number;
}
