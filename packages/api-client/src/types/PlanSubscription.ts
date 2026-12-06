export interface PlanSubscription {
  id: string;
  subscriptionNumber: string;
  ownerUserId: string;
  planCode: string;
  planVersion: number;
  kind: 'MembershipPlan' | 'BureauService';
  branchId: string | null;
  matchmakerId: string | null;
  status: string;
  priceMinorUnits: number;
  currency: string;
  paymentOrderId: string | null;
  startsOn: string;
  endsOn: string | null;
  cancelAtPeriodEnd: boolean;
  cancelledOn: string | null;
  cancellationReason: string | null;
}
