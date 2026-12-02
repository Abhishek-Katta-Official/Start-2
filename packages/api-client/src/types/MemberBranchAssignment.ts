export interface MemberBranchAssignment {
  id: string;
  memberTenantId: string;
  branchId: string;
  assignedOn: string;
  unassignedOn: string | null;
  assignmentReason: string;
  remarks: string | null;
  assignedByUserId: string;
}
