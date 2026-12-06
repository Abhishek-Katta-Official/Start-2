export interface TenantAuditEntry {
  id: string;
  action: string;
  actorUserId: string | null;
  reason: string | null;
  changeSummary: string | null;
  occurredOn: string;
}
