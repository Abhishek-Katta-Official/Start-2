import type { BranchOpeningPeriod } from '@matrimony/api-client';
import { weekDays } from '@matrimony/ui';

const dayIndex = (day: string) => weekDays.findIndex((weekDay) => weekDay === day);

export const describePeriod = (period: BranchOpeningPeriod) => `${period.day}, ${period.opensAt} to ${period.closesAt}`;

export const mergePeriods = (current: readonly BranchOpeningPeriod[], added: readonly BranchOpeningPeriod[]) =>
  [...current.filter((period) => !added.some((item) => describePeriod(item) === describePeriod(period))), ...added]
    .sort((first, second) => dayIndex(first.day) - dayIndex(second.day) || first.opensAt.localeCompare(second.opensAt));

export const mapPeriods = (days: readonly string[], opensAt: string, closesAt: string): BranchOpeningPeriod[] => days.map((day) => ({ day, opensAt, closesAt }));
