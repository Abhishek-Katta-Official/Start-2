import type { ReactNode } from 'react';
import type { MatchmakerProposal } from '@matrimony/api-client';

export interface MatchmakerProposalSummaryProps {
  proposal: MatchmakerProposal;
  children?: ReactNode;
}
