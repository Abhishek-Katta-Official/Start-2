import { useState } from 'react';
import { FormCard, PremiumButton, TextField, countLabel } from '@matrimony/ui';
import type { DeskWorkloadCardProps } from '../../types/DeskWorkloadCardProps';

export function DeskWorkloadCard({ row, canEdit, isBusy, onSave }: DeskWorkloadCardProps) {
  const [limit, setLimit] = useState(String(row.capacityLimit));
  const value = Number(limit);
  const isValid = Number.isInteger(value) && value >= 1 && value <= 500;
  return (
    <FormCard title={row.displayName} subtitle={`${row.activeCount} of ${row.capacityLimit} members · ${countLabel(row.changeRequestCount, 'change request', 'change requests')}`}>
      {canEdit && <TextField label="Member limit" value={limit} onChangeText={setLimit} keyboardType="number-pad" hint="From 1 to 500." maxLength={3} />}
      {canEdit && <PremiumButton label="Save limit" variant="primary" isDisabled={isBusy || !isValid || value === row.capacityLimit} onPress={() => onSave(value)} />}
    </FormCard>
  );
}
