import type { BranchOpeningPeriod } from '@matrimony/api-client';
import { weekDays } from '../constants/weekDays';

interface DayGroup {
  first: string;
  last: string;
  hours: string;
}

const describeDayHours = (periods: readonly BranchOpeningPeriod[], day: string) =>
  periods.filter((period) => period.day === day).map((period) => (period.opensAt === period.closesAt ? 'all day' : `${period.opensAt} to ${period.closesAt}`)).join(', ') || 'closed';

const appendDay = (groups: DayGroup[], day: string, hours: string): DayGroup[] => {
  const last = groups.at(-1);
  return last?.hours === hours ? [...groups.slice(0, -1), { ...last, last: day }] : [...groups, { first: day, last: day, hours }];
};

export const listOpeningHours = (periods: readonly BranchOpeningPeriod[]) =>
  periods.length === 0 ? [] : weekDays
    .reduce<DayGroup[]>((groups, day) => appendDay(groups, day, describeDayHours(periods, day)), [])
    .map((group) => `${group.first === group.last ? group.first : `${group.first} to ${group.last}`}: ${group.hours}`);
