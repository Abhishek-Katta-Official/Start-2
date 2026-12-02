export interface MemberStatusChange {
  id: string;
  previousStatus: string | null;
  newStatus: string;
  reasonCode: string;
  remarks: string | null;
  changedByUserId: string | null;
  changedOn: string;
  correlationId: string | null;
}
