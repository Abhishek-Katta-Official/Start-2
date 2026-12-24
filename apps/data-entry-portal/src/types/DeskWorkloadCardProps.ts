import type { MatchmakerWorkload } from '@matrimony/api-client';

export interface DeskWorkloadCardProps {
  row: MatchmakerWorkload;
  canEdit: boolean;
  isBusy: boolean;
  onSave: (limit: number) => void;
}
