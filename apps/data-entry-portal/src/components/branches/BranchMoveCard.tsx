import { FormCard, Notice, PremiumButton, TextField, describeError, shortDate } from '@matrimony/ui';
import { useBranchMoveAnswer } from '../../hooks/useBranchMoveAnswer';
import type { BranchMoveCardProps } from '../../types/BranchMoveCardProps';

export function BranchMoveCard({ move }: BranchMoveCardProps) {
  const answer = useBranchMoveAnswer(move.id);
  const can = (action: string) => move.availableActions.includes(action);
  return (
    <FormCard title={move.memberName} subtitle={`From ${move.fromBranchName} to ${move.toBranchName}. Asked by ${move.requestedByName ?? 'a colleague'} on ${shortDate(move.requestedOn)}, open until ${shortDate(move.expiresOn)}.`}>
      <Notice tone="info" title="Why" message={move.reason} />
      {answer.error && <Notice tone="danger" title={describeError(answer.error) ?? 'The answer could not be saved.'} />}
      {can('decline') && <TextField label="Note" value={answer.note} onChangeText={answer.setNote} hint="Needed when you decline, at least 5 characters." multiline maxLength={500} />}
      {can('accept') && <PremiumButton label="Accept member" variant="primary" isDisabled={answer.isBusy} onPress={() => answer.accept()} />}
      {can('decline') && !can('accept') && <Notice tone="info" title="Someone else has to accept" message="You asked for this move yourself." />}
      {can('decline') && <PremiumButton label="Decline" variant="secondary" isDisabled={answer.isBusy || answer.note.trim().length < 5} onPress={() => answer.decline()} />}
      {can('cancel') && <PremiumButton label="Take back the request" variant="ghost" isDisabled={answer.isBusy} onPress={() => answer.cancel()} />}
    </FormCard>
  );
}
