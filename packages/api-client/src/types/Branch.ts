import type { BranchOpening } from './BranchOpening';

export interface Branch {
  id: string;
  tenantId: string;
  name: string;
  city: string;
  address: string;
  phoneNumber: string;
  email: string | null;
  kind: string;
  status: string;
  timeZoneId: string;
  opening: BranchOpening;
}
