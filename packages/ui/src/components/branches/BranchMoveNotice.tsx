import { describeError } from '../../formatting/describeError';
import { shortDate } from '../../formatting/shortDate';
import { useMemberBranchMoves } from '../../hooks/useMemberBranchMoves';
import type { BranchMoveNoticeProps } from '../../types/BranchMoveNoticeProps';
import { PremiumButton } from '../actions/PremiumButton';
import { Notice } from '../feedback/Notice';
import { FormCard } from '../layout/FormCard';

export function BranchMoveNotice({ memberUserId }: BranchMoveNoticeProps) {
  const { open, latest, refuse } = useMemberBranchMoves(memberUserId);
  return (
    <>
      {refuse.error && <Notice tone="danger" title={describeError(refuse.error) ?? 'This could not be saved.'} />}
      {latest?.status === 'RefusedByMember' && <Notice tone="success" title={`You stay at ${latest.fromBranchName}`} message="Nothing changes, and the branch knows." />}
      {open.map((move) => (
        <FormCard key={move.id} title={`Your branch asks to move you to ${move.toBranchName}`} subtitle={`You are at ${move.fromBranchName} now. If the new branch accepts, your matchmaker and the permission you gave them end, and you choose a new matchmaker there. Without an answer the request ends on ${shortDate(move.expiresOn)}.`}>
          <Notice tone="info" title="Why" message={move.reason} />
          <PremiumButton label={`Stay at ${move.fromBranchName}`} variant="secondary" isDisabled={refuse.isPending} onPress={() => refuse.mutate(move.id)} />
        </FormCard>
      ))}
    </>
  );
}
