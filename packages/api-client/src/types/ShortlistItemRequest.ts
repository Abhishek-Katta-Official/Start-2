export interface ShortlistItemRequest {
  candidateUserId: string;
  source?: string | null;
  priority?: string | null;
  reviewStatus?: string | null;
  note?: string | null;
}
