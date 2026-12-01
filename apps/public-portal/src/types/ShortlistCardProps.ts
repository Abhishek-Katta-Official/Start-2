import type { ShortlistEntry } from '@matrimony/api-client';

export interface ShortlistCardProps {
  entry: ShortlistEntry;
  onRemove: (candidateUserId: string) => void;
}
