export interface MemberRelationship {
  id: string;
  memberId: string;
  relatedMemberId: string;
  relatedMemberNumber: string | null;
  relationshipType: string;
  status: string;
  isVerified: boolean;
  createdOn: string;
}
