import type { MatchmakerService } from '@matrimony/api-client';
import type { MatchmakerChanges } from './MatchmakerChanges';

export interface MatchmakerProposalListProps {
  service: MatchmakerService;
  changes: MatchmakerChanges;
  onViewProfile?: (profileId: string) => void;
}
