import type { MatchmakerPermissionRecording, MatchmakerProposalRequest, MatchmakerReassignment } from '@matrimony/api-client';

export interface DeskChanges {
  error: unknown;
  isBusy: boolean;
  recordPermission: (recording: MatchmakerPermissionRecording) => void;
  withdrawPermission: () => void;
  propose: (proposal: MatchmakerProposalRequest, onDone: () => void) => void;
  withdrawProposal: (proposalId: string) => void;
  assign: (reassignment: MatchmakerReassignment) => void;
}
