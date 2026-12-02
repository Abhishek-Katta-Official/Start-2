export interface ProfileMedia {
  id: string;
  profileId: string;
  ownerUserId: string;
  mediaType: 'ProfilePhoto' | 'GalleryPhoto' | 'Horoscope';
  fileName: string;
  contentType: string;
  sizeInBytes: number;
  isPrimary: boolean;
  displayOrder: number;
  approvalStatus: 'Pending' | 'Approved' | 'Rejected';
  visibility: 'Public' | 'Registered' | 'Matches' | 'OnRequest' | 'Private';
  uploadedOn: string;
  rejectionReason: string | null;
  contentPath: string;
}
