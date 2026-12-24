import type { BranchClosedDate } from '@matrimony/api-client';

export interface ClosedDateFormProps {
  onAdd: (closedDate: BranchClosedDate) => void;
}
