import { useState } from 'react';
import type { MatchmakerDeclineFormProps } from '../../types/MatchmakerDeclineFormProps';
import { ActionRow } from '../actions/ActionRow';
import { PremiumButton } from '../actions/PremiumButton';
import { SelectField } from '../inputs/SelectField';
import { TextField } from '../inputs/TextField';

export function MatchmakerDeclineForm({ reasons, onSend, onCancel, isBusy }: MatchmakerDeclineFormProps) {
  const [title, setTitle] = useState<string[]>([]);
  const [note, setNote] = useState('');
  const reasonCode = reasons.find((reason) => reason.title === title[0])?.code;
  return (
    <>
      <SelectField label="Why not?" options={reasons.map((reason) => reason.title)} selected={title} onChange={setTitle} />
      <TextField label="Note for your matchmaker (optional)" value={note} onChangeText={setNote} multiline maxLength={500} />
      <PremiumButton label="Send answer" variant="secondary" isDisabled={isBusy || !reasonCode} onPress={() => onSend({ isInterested: false, reasonCode, note: note.trim() || undefined })} />
      <ActionRow actions={[{ label: 'Cancel', onPress: onCancel, variant: 'ghost' }]} />
    </>
  );
}
