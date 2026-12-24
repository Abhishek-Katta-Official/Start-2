import type { ShortlistEntry } from '@matrimony/api-client';

export interface AssistedShortlistProps {
  entries: ShortlistEntry[];
  limit: number;
  onRemove: (candidateUserId: string) => void;
  canSend: boolean;
  canShortlist: boolean;
  onSend: (entry: ShortlistEntry) => void;
}
