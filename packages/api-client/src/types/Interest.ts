import type { InterestAction } from './InterestAction';
import type { InterestStatus } from './InterestStatus';

export interface Interest {
  id: string;
  interestNumber: string;
  direction: 'Received' | 'Sent';
  otherUserId: string;
  otherDisplayName: string;
  otherInitials: string;
  otherAge: number | null;
  otherCity: string | null;
  otherReligion: string | null;
  otherOccupation: string | null;
  message: string | null;
  status: InterestStatus;
  source: 'Self' | 'Family' | 'Matchmaker' | 'Admin';
  sentOn: string;
  expiresOn: string;
  respondedOn: string | null;
  closedOn: string | null;
  isSentOnBehalf: boolean;
  connectionId: string | null;
  availableActions: InterestAction[];
}
