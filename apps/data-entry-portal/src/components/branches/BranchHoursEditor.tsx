import { FormCard, Notice, PremiumButton, describeError } from '@matrimony/ui';
import { useBranchHours } from '../../hooks/useBranchHours';
import { describePeriod } from '../../mappers/branchHoursMapper';
import type { BranchSectionProps } from '../../types/BranchSectionProps';
import { ClosedDateForm } from './ClosedDateForm';
import { OpeningPeriodForm } from './OpeningPeriodForm';
import { RemovableRow } from './RemovableRow';

export function BranchHoursEditor({ detail, onSaved }: BranchSectionProps) {
  const hours = useBranchHours({ detail, onSaved });
  const { periods, closedDates } = hours.draft;
  return (
    <FormCard title="Opening hours" subtitle={`Times are in ${detail.branch.timeZoneId}. A closing time before the opening time means the next day.`}>
      {hours.change.error && <Notice tone="danger" title={describeError(hours.change.error) ?? 'The hours could not be saved.'} />}
      {periods.length === 0 && <Notice tone="info" title="No opening hours yet" message="Members are told to ask the branch." />}
      {periods.map((period) => <RemovableRow key={describePeriod(period)} label={describePeriod(period)} isReadOnly={!detail.canEdit} onRemove={() => hours.removePeriod(period)} />)}
      {detail.canEdit && <OpeningPeriodForm onAdd={hours.addPeriods} />}
      {closedDates.map((closed) => <RemovableRow key={closed.date} label={`Closed on ${closed.date}: ${closed.reason}`} isReadOnly={!detail.canEdit} onRemove={() => hours.removeClosedDate(closed.date)} />)}
      {detail.canEdit && <ClosedDateForm onAdd={hours.addClosedDate} />}
      {detail.canEdit && <PremiumButton label="Save hours" variant="primary" isDisabled={hours.change.isPending} onPress={hours.save} />}
    </FormCard>
  );
}
