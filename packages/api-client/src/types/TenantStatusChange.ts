export interface TenantStatusChange {
  id: string;
  fromStatus: string | null;
  toStatus: string;
  action: string;
  reason: string | null;
  actorUserId: string | null;
  changedOn: string;
}
