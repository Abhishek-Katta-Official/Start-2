import type { ShortlistCandidate } from './ShortlistCandidate';
import type { ShortlistTag } from './ShortlistTag';

export interface ShortlistItem {
  id: string;
  shortlistId: string;
  candidateUserId: string;
  source: string;
  priority: string;
  reviewStatus: string;
  displayOrder: number;
  note: string | null;
  addedOn: string;
  isAddedOnBehalf: boolean;
  isAlreadySaved: boolean;
  isAvailable: boolean;
  candidate: ShortlistCandidate | null;
  tags: ShortlistTag[];
  noteCount: number;
  openReminderCount: number;
}
