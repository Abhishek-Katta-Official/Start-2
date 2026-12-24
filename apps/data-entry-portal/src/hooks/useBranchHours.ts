import { useState } from 'react';
import { branchDeskApi, type BranchClosedDate, type BranchOpeningPeriod } from '@matrimony/api-client';
import { mergePeriods } from '../mappers/branchHoursMapper';
import type { BranchHoursDraft } from '../types/BranchHoursDraft';
import type { BranchSectionProps } from '../types/BranchSectionProps';
import { useBranchChange } from './useBranchChange';

export function useBranchHours({ detail, onSaved }: BranchSectionProps) {
  const [draft, setDraft] = useState<BranchHoursDraft>({ periods: detail.opening.periods, closedDates: detail.opening.closedDates });
  const change = useBranchChange({ detail, onSaved });
  return {
    draft,
    change,
    addPeriods: (added: BranchOpeningPeriod[]) => setDraft((current) => ({ ...current, periods: mergePeriods(current.periods, added) })),
    removePeriod: (removed: BranchOpeningPeriod) => setDraft((current) => ({ ...current, periods: current.periods.filter((period) => period !== removed) })),
    addClosedDate: (added: BranchClosedDate) => setDraft((current) => ({ ...current, closedDates: [...current.closedDates.filter((item) => item.date !== added.date), added].sort((first, second) => first.date.localeCompare(second.date)) })),
    removeClosedDate: (date: string) => setDraft((current) => ({ ...current, closedDates: current.closedDates.filter((item) => item.date !== date) })),
    save: () => change.mutate(() => branchDeskApi.saveHours(detail.branch.id, { ...draft, expectedRevision: detail.branch.revision })),
  };
}
