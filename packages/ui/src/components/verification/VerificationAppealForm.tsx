import { useState } from 'react';
import type { VerificationStepProps } from '../../types/VerificationStepProps';
import { ActionRow } from '../actions/ActionRow';
import { PremiumButton } from '../actions/PremiumButton';
import { TextField } from '../inputs/TextField';

export function VerificationAppealForm({ check, changes }: VerificationStepProps) {
  const [text, setText] = useState('');
  const item = check.latest;
  return (
    <>
      <TextField label="Why is the decision wrong?" value={text} onChangeText={setText} multiline maxLength={1000} hint="A different reviewer looks at it. You can ask once for each decision." />
      {item && <PremiumButton label="Send to a second reviewer" variant="gold" isDisabled={!text.trim() || changes.isBusy} onPress={() => changes.appeal(item, text)} />}
      <ActionRow actions={[{ label: 'Cancel', onPress: changes.cancel, variant: 'ghost' }]} />
    </>
  );
}
