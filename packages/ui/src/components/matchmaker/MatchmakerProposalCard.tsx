import { useState } from 'react';
import { mapMatchmakerProposalActions } from '../../mappers/matchmakerActionMapper';
import type { MatchmakerProposalCardProps } from '../../types/MatchmakerProposalCardProps';
import { ActionRow } from '../actions/ActionRow';
import { Notice } from '../feedback/Notice';
import { MatchmakerDeclineForm } from './MatchmakerDeclineForm';
import { MatchmakerProposalSummary } from './MatchmakerProposalSummary';

export function MatchmakerProposalCard({ proposal, reasons, changes, onViewProfile }: MatchmakerProposalCardProps) {
  const [isDeclining, setIsDeclining] = useState(false);
  return (
    <MatchmakerProposalSummary proposal={proposal}>
      {proposal.status === 'Interested' && <Notice tone="info" title="No interest has been sent yet" message="Open their profile when you are ready to send one." />}
      {isDeclining && <MatchmakerDeclineForm reasons={reasons} isBusy={changes.isBusy} onCancel={() => setIsDeclining(false)} onSend={(answer) => changes.answerProposal(proposal.id, answer)} />}
      <ActionRow actions={mapMatchmakerProposalActions(proposal, changes, isDeclining ? undefined : () => setIsDeclining(true), onViewProfile)} />
    </MatchmakerProposalSummary>
  );
}
