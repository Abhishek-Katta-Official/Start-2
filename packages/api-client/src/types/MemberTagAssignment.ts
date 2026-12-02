export interface MemberTagAssignment {
  id: string;
  tagId: string;
  tagCode: string | null;
  tagName: string | null;
  assignedOn: string;
  assignedByUserId: string;
  removedOn: string | null;
  removedByUserId: string | null;
}
