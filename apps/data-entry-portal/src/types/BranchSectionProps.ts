import type { BranchDeskDetail } from '@matrimony/api-client';

export interface BranchSectionProps {
  detail: BranchDeskDetail;
  onSaved?: (detail: BranchDeskDetail) => void;
}
