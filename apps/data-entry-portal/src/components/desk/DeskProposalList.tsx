import { ActionRow, FormCard, MatchmakerProposalSummary, Notice } from '@matrimony/ui';
import type { DeskSectionProps } from '../../types/DeskSectionProps';

export function DeskProposalList({ detail, changes }: DeskSectionProps) {
  return (
    <FormCard title="Proposed matches" subtitle="With the member's answers.">
      {detail.proposals.length === 0 && <Notice tone="info" title="No proposed matches yet" />}
      {detail.proposals.map((proposal) => (
        <MatchmakerProposalSummary key={proposal.id} proposal={proposal}>
          {detail.isMine && proposal.status === 'Presented' && <ActionRow actions={[{ label: 'Take back', onPress: () => changes.withdrawProposal(proposal.id), variant: 'ghost' }]} />}
        </MatchmakerProposalSummary>
      ))}
    </FormCard>
  );
}
