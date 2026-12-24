export interface BranchDetailsRequest {
  name: string;
  kind: string;
  city: string;
  address: string;
  phoneNumber: string;
  email: string | null;
  timeZoneId: string;
}
