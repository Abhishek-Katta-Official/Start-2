import type { MatchmakerPermissionRequest, MatchmakerProposalAnswer } from '@matrimony/api-client';

export interface MatchmakerChanges {
  error: unknown;
  isBusy: boolean;
  savePermission: (request: MatchmakerPermissionRequest) => void;
  withdrawPermission: () => void;
  requestChange: (reason: string) => void;
  answerProposal: (proposalId: string, answer: MatchmakerProposalAnswer) => void;
}
