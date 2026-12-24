import type { MatchmakerAnswerReason, MatchmakerProposal } from '@matrimony/api-client';
import type { MatchmakerChanges } from './MatchmakerChanges';

export interface MatchmakerProposalCardProps {
  proposal: MatchmakerProposal;
  reasons: readonly MatchmakerAnswerReason[];
  changes: MatchmakerChanges;
  onViewProfile?: (profileId: string) => void;
}
