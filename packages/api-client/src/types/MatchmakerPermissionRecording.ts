export interface MatchmakerPermissionRecording {
  actions: string[];
  days: number;
  method: 'InPerson' | 'Phone';
  note: string;
}
