export interface BranchRecord {
  id: string;
  tenantId: string;
  code: string;
  name: string;
  kind: string;
  city: string;
  address: string;
  phoneNumber: string;
  email: string | null;
  timeZoneId: string;
  status: string;
  openedOn: string | null;
  closedOn: string | null;
  revision: number;
}
