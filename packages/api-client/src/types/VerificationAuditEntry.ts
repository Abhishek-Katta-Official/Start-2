export interface VerificationAuditEntry {
  action: string;
  actorName: string | null;
  evidenceId: string | null;
  code: string | null;
  occurredOn: string;
}
