export interface InterestHistoryEntry {
  previousStatus: string | null;
  newStatus: string;
  changedBy: string;
  reason: string | null;
  changedOn: string;
}
