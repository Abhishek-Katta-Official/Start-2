import type { MatchmakerAnswerReason, MatchmakerProposalAnswer } from '@matrimony/api-client';

export interface MatchmakerDeclineFormProps {
  reasons: readonly MatchmakerAnswerReason[];
  onSend: (answer: MatchmakerProposalAnswer) => void;
  onCancel: () => void;
  isBusy: boolean;
}
