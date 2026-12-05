export interface ShortlistActivity {
  id: string;
  action: string;
  isByOwner: boolean;
  detail: string | null;
  occurredOn: string;
}
