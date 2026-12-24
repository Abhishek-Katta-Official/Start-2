export interface MatchmakerActivity {
  id: string;
  action: string;
  title: string;
  actorName: string | null;
  targetUserId: string | null;
  targetName: string | null;
  occurredOn: string;
}
