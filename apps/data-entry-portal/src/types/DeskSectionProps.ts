import type { DeskMemberDetail } from '@matrimony/api-client';
import type { DeskChanges } from './DeskChanges';

export interface DeskSectionProps {
  detail: DeskMemberDetail;
  changes: DeskChanges;
}
