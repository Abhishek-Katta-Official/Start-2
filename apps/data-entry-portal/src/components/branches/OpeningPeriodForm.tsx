import { useState } from 'react';
import { FormSection, PremiumButton, SelectField, weekDays } from '@matrimony/ui';
import { quarterHours } from '../../constants/quarterHours';
import { mapPeriods } from '../../mappers/branchHoursMapper';
import type { OpeningPeriodFormProps } from '../../types/OpeningPeriodFormProps';

export function OpeningPeriodForm({ onAdd }: OpeningPeriodFormProps) {
  const [days, setDays] = useState<string[]>([]);
  const [opensAt, setOpensAt] = useState('10:00');
  const [closesAt, setClosesAt] = useState('18:30');
  return (
    <FormSection title="Add opening hours">
      <SelectField label="Days" options={weekDays} selected={days} onChange={setDays} allowsMultiple />
      <SelectField label="Opens at" options={quarterHours} selected={[opensAt]} onChange={(selected) => setOpensAt(selected[0] ?? opensAt)} isRequired />
      <SelectField label="Closes at" options={quarterHours} selected={[closesAt]} onChange={(selected) => setClosesAt(selected[0] ?? closesAt)} isRequired />
      <PremiumButton label="Add hours" variant="secondary" isDisabled={days.length === 0} onPress={() => [onAdd(mapPeriods(days, opensAt, closesAt)), setDays([])]} />
    </FormSection>
  );
}
