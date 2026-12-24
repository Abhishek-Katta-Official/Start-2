import { useState } from 'react';
import { FormSection, PremiumButton, TextField } from '@matrimony/ui';
import { isCalendarDate } from '../../helpers/isCalendarDate';
import type { ClosedDateFormProps } from '../../types/ClosedDateFormProps';

export function ClosedDateForm({ onAdd }: ClosedDateFormProps) {
  const [date, setDate] = useState('');
  const [reason, setReason] = useState('');
  return (
    <FormSection title="Add a closed date">
      <TextField label="Date" value={date} onChangeText={setDate} placeholder="2027-01-14" hint="Year, month, day." maxLength={10} />
      <TextField label="Why" value={reason} onChangeText={setReason} placeholder="Sankranti" maxLength={100} />
      <PremiumButton label="Add closed date" variant="secondary" isDisabled={!isCalendarDate(date) || reason.trim().length < 2} onPress={() => onAdd({ date, reason: reason.trim() })} />
    </FormSection>
  );
}
