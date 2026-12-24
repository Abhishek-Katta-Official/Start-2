import type { BranchClosedDate } from '@matrimony/api-client';

const describeDate = (date: string) => new Date(`${date}T00:00:00Z`).toLocaleDateString('en-IN', { day: 'numeric', month: 'short', timeZone: 'UTC' });

export const listClosedDates = (closedDates: readonly BranchClosedDate[], today = new Date().toISOString().slice(0, 10)) =>
  closedDates.filter((closed) => closed.date >= today).slice(0, 3).map((closed) => `Closed on ${describeDate(closed.date)}: ${closed.reason}`);
