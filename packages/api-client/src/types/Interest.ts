export interface Interest {
  id: string;
  direction: 'Received' | 'Sent';
  otherUserId: string;
  otherDisplayName: string;
  otherInitials: string;
  otherAge: number | null;
  otherCity: string | null;
  otherReligion: string | null;
  otherOccupation: string | null;
  message: string | null;
  status: 'Sent' | 'Accepted' | 'Declined' | 'Withdrawn' | 'Expired';
  sentOn: string;
  expiresOn: string;
  respondedOn: string | null;
  isSentOnBehalf: boolean;
}
