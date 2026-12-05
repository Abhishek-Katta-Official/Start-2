import type { ShortlistSummary } from '@matrimony/api-client';

export interface ShortlistListCardProps {
  summary: ShortlistSummary;
  onOpen: (shortlistId: string) => void;
  onArchive: (shortlistId: string) => void;
  onRestore: (shortlistId: string) => void;
  onDelete: (shortlistId: string) => void;
}
