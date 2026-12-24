import type { MatchmakerProposalStatus } from './MatchmakerProposalStatus';

export interface MatchmakerProposal {
  id: string;
  candidateUserId: string;
  profileId?: string | null;
  displayName: string;
  age: number | null;
  city: string | null;
  highestEducation: string | null;
  occupation: string | null;
  isAvailable: boolean;
  reason: string;
  status: MatchmakerProposalStatus;
  presentedOn: string;
  expiresOn: string;
  answeredOn: string | null;
  answerReason: string | null;
  answerNote: string | null;
}
