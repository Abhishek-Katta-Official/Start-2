import type { MatchmakerProposalListProps } from '../../types/MatchmakerProposalListProps';
import { Notice } from '../feedback/Notice';
import { FormCard } from '../layout/FormCard';
import { MatchmakerProposalCard } from './MatchmakerProposalCard';

export function MatchmakerProposalList({ service, changes, onViewProfile }: MatchmakerProposalListProps) {
  return (
    <FormCard title="Proposed matches" subtitle="The other person is not told. Saying Interested does not contact them.">
      {service.proposals.length === 0 && <Notice tone="info" title="No proposed matches yet" />}
      {service.proposals.map((proposal) => (
        <MatchmakerProposalCard key={proposal.id} proposal={proposal} reasons={service.answerReasons} changes={changes} onViewProfile={onViewProfile} />
      ))}
    </FormCard>
  );
}
