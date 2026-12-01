export interface OpenBackOfficeCaseRequest {
  type: string;
  memberUserId: string | null;
  summary: string;
  amount: number | null;
}
