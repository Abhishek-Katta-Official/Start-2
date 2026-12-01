export interface BackOfficeCase {
  id: string;
  type: string;
  memberUserId: string | null;
  summary: string;
  amount: number | null;
  status: 'Pending' | 'Approved' | 'Rejected' | 'Flagged';
  raisedByUserId: string;
  resolution: string | null;
  resolvedOn: string | null;
  createdOn: string;
}
