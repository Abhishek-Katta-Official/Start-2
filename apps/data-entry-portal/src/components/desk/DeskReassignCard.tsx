import { useState } from 'react';
import { FormCard, PremiumButton, SelectField, TextField } from '@matrimony/ui';
import { useBureauDirectory } from '../../hooks/useBureauDirectory';
import { describeReassignTarget, listReassignTargets } from '../../mappers/reassignMapper';
import type { DeskSectionProps } from '../../types/DeskSectionProps';

export function DeskReassignCard({ detail, changes }: DeskSectionProps) {
  const targets = listReassignTargets(useBureauDirectory().matchmakers, detail.member);
  const [choice, setChoice] = useState<string[]>([]);
  const [reason, setReason] = useState('');
  const target = targets.find((matchmaker) => describeReassignTarget(matchmaker) === choice[0]);
  return (
    <FormCard title="Change matchmaker" subtitle="The current permission ends. The new matchmaker must ask again.">
      <SelectField label="New matchmaker" options={targets.map(describeReassignTarget)} selected={choice} onChange={setChoice} />
      <TextField label="Reason" value={reason} onChangeText={setReason} hint="The member will read this. At least 5 characters." multiline maxLength={500} isRequired />
      <PremiumButton label="Change matchmaker" variant="secondary" isDisabled={changes.isBusy || !target?.hasRoom || reason.trim().length < 5} onPress={() => changes.assign({ matchmakerId: target!.id, reason: reason.trim() })} />
    </FormCard>
  );
}
