import type { BranchOpeningPeriod } from '@matrimony/api-client';

export interface OpeningPeriodFormProps {
  onAdd: (periods: BranchOpeningPeriod[]) => void;
}
