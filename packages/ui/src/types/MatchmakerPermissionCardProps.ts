import type { MatchmakerService } from '@matrimony/api-client';
import type { MatchmakerChanges } from './MatchmakerChanges';

export interface MatchmakerPermissionCardProps {
  service: MatchmakerService;
  changes: MatchmakerChanges;
}
