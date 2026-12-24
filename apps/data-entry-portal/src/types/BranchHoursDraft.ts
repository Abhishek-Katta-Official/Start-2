import type { BranchClosedDate, BranchOpeningPeriod } from '@matrimony/api-client';

export interface BranchHoursDraft {
  periods: BranchOpeningPeriod[];
  closedDates: BranchClosedDate[];
}
