import type { InterestNextActions } from './InterestNextActions';

export interface InterestConnection {
  id: string;
  otherUserId: string;
  otherDisplayName: string;
  otherInitials: string;
  otherAge: number | null;
  otherCity: string | null;
  otherOccupation: string | null;
  status: 'Active' | 'Paused' | 'Closed' | 'Blocked';
  establishedByInterestId: string;
  establishedOn: string;
  closedOn: string | null;
  closureReason: string | null;
  canClose: boolean;
  nextActions: InterestNextActions;
}
