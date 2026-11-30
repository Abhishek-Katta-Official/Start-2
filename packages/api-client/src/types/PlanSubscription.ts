export interface PlanSubscription {
  id: string;
  planCode: string;
  kind: string;
  branchId: string | null;
  matchmakerId: string | null;
  status: string;
  startsOn: string;
  endsOn: string | null;
}
