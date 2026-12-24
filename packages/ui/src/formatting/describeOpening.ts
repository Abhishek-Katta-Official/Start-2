import type { BranchOpening } from '@matrimony/api-client';

const dayMilliseconds = 86_400_000;

const toWallClock = (moment: string) => new Date(`${moment.slice(0, 19)}Z`);

const readBranchNow = (changesOn: string, now: number) => new Date(now + (toWallClock(changesOn).getTime() - new Date(changesOn).getTime()));

const countDays = (from: Date, to: Date) => Math.floor(to.getTime() / dayMilliseconds) - Math.floor(from.getTime() / dayMilliseconds);

const describeDay = (day: Date, daysAhead: number) =>
  daysAhead <= 0 ? 'today' : daysAhead === 1 ? 'tomorrow' : day.toLocaleDateString('en-IN', daysAhead < 7 ? { weekday: 'long', timeZone: 'UTC' } : { day: 'numeric', month: 'short', timeZone: 'UTC' });

const describeMoment = (changesOn: string, now: number) => {
  const moment = toWallClock(changesOn);
  return { day: describeDay(moment, countDays(readBranchNow(changesOn, now), moment)), time: changesOn.slice(11, 16) };
};

export const describeOpening = (opening: BranchOpening, now = Date.now()) => {
  const change = opening.changesOn ? describeMoment(opening.changesOn, now) : null;
  return opening.isOpen
    ? change ? `Open until ${change.day === 'today' ? '' : `${change.day} `}${change.time}` : 'Open all day'
    : change ? `Closed, opens ${change.day} at ${change.time}` : opening.periods.length === 0 ? 'Ask the branch for its hours' : 'Closed for now';
};
