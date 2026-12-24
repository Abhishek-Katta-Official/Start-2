export interface BranchHistoryItem {
  id: string;
  title: string;
  reason: string | null;
  actorName: string | null;
  occurredOn: string;
}
