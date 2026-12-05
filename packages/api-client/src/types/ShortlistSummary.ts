export interface ShortlistSummary {
  id: string;
  name: string;
  description: string | null;
  isDefault: boolean;
  status: string;
  displayOrder: number;
  candidateCount: number;
  lastActivityOn: string;
}
