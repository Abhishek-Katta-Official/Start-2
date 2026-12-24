import { useState } from 'react';
import type { MatchmakerChangeRequestFormProps } from '../../types/MatchmakerChangeRequestFormProps';
import { ActionRow } from '../actions/ActionRow';
import { PremiumButton } from '../actions/PremiumButton';
import { TextField } from '../inputs/TextField';

export function MatchmakerChangeRequestForm({ onSend, onCancel, isBusy }: MatchmakerChangeRequestFormProps) {
  const [reason, setReason] = useState('');
  return (
    <>
      <TextField label="Why would you like someone else?" value={reason} onChangeText={setReason} hint="At least 5 characters. The branch will read this." multiline maxLength={500} />
      <PremiumButton label="Send request" variant="secondary" isDisabled={isBusy || reason.trim().length < 5} onPress={() => onSend(reason.trim())} />
      <ActionRow actions={[{ label: 'Cancel', onPress: onCancel, variant: 'ghost' }]} />
    </>
  );
}
