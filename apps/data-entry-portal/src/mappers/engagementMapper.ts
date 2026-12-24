import type { InterestInbox, ProfileCard, SendInterestRequest, ShortlistEntry } from '@matrimony/api-client';
import type { InterestDraft } from '../types/InterestDraft';

const hasOpenInterest = (inbox: InterestInbox | undefined, candidateUserId: string) =>
  [...(inbox?.received ?? []), ...(inbox?.sent ?? [])].some((item) => item.otherUserId === candidateUserId && (item.status === 'Pending' || item.status === 'Accepted'));

export const listEngageableCandidates = (found: ProfileCard[], inbox: InterestInbox | undefined): ProfileCard[] =>
  found.filter((card) => !hasOpenInterest(inbox, card.ownerUserId));

export const mapAssistedSendRequest = (draft: InterestDraft, message: string): SendInterestRequest => ({
  receiverUserId: draft.candidateUserId,
  message: message.trim() || null,
});

export const describeAssistedUsage = (inbox: InterestInbox): string =>
  `${inbox.sentToday} of ${inbox.dailyLimit} interests sent today for this member${inbox.hasPaidPlan ? '' : ' (free plan)'}.`;

export const describeShortlistEntry = (entry: ShortlistEntry): string =>
  [entry.age ? `${entry.age}` : null, entry.city, entry.religion, entry.occupation, entry.isAddedOnBehalf ? 'added by matchmaker' : 'added by member'].filter(Boolean).join(' · ');
