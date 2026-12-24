import { Notice, PremiumButton, TextField } from '@matrimony/ui';
import { matchmakerActionCopy } from '../../constants/matchmakerActionCopy';
import type { MatchmakerStatusFieldsProps } from '../../types/MatchmakerStatusFieldsProps';

export function MatchmakerStatusFields({ card, action, isBusy }: MatchmakerStatusFieldsProps) {
  const copy = matchmakerActionCopy[action];
  return (
    <>
      <Notice tone="info" title={copy.note} />
      {copy.needsReason && <TextField label="Reason" value={card.reason} onChangeText={card.setReason} hint="Kept in the history. At least 5 characters." multiline maxLength={500} isRequired />}
      <PremiumButton label={copy.label} variant="primary" isDisabled={isBusy || (copy.needsReason && card.reason.trim().length < 5)} onPress={() => card.apply(action)} />
      <PremiumButton label="Cancel" variant="ghost" onPress={card.close} />
    </>
  );
}
