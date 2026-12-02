export interface MemberDeletionRequest {
  id: string;
  memberId: string;
  requestedByUserId: string;
  requestType: string;
  reasonCode: string;
  remarks: string | null;
  status: string;
  requestedOn: string;
  reviewedOn: string | null;
  reviewedByUserId: string | null;
  reviewRemarks: string | null;
  completedOn: string | null;
}
