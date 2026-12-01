import type { InterestInbox, Shortlist } from '@matrimony/api-client';

export const describeDailyUsage = (inbox: InterestInbox): string =>
  `${inbox.sentToday} of ${inbox.dailyLimit} interests sent today${inbox.hasPaidPlan ? '' : ' on the free plan'}.`;

export const describeShortlistUsage = (shortlist: Shortlist): string =>
  `${shortlist.items.length} of ${shortlist.limit} profiles. Only you can see your shortlist.`;

export const describeShortlistNote = (note: string | null, isAddedOnBehalf: boolean): string | undefined =>
  [note ? `“${note}”` : null, isAddedOnBehalf ? 'Added by your matchmaker' : null].filter(Boolean).join(' · ') || undefined;
