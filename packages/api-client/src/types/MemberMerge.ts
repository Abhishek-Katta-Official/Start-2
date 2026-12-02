export interface MemberMerge {
  id: string;
  sourceMemberId: string;
  targetMemberId: string;
  mergeReason: string;
  mergedOn: string;
  mergedByUserId: string;
  mergeReference: string | null;
  mergePlan: string;
}
