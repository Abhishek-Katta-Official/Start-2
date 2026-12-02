export interface ProfileDocument {
  id: string;
  profileId: string;
  ownerUserId: string;
  documentType: string;
  fileName: string;
  contentType: string;
  sizeInBytes: number;
  approvalStatus: 'Pending' | 'Approved' | 'Rejected';
  uploadedOn: string;
  reviewedOn: string | null;
  rejectionReason: string | null;
  contentPath: string;
}
