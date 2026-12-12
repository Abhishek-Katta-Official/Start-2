import type { Interest } from '@matrimony/api-client';
import { interestKindDeclineMessage } from '../constants/interestKindDeclineMessage';

const statusLabels: Record<Interest['status'], string> = {
  Pending: 'Awaiting reply',
  Accepted: 'Connected',
  Declined: 'Declined',
  Withdrawn: 'Withdrawn',
  Expired: 'Expired',
  Cancelled: 'Cancelled',
  InformationRequested: 'More information requested',
  ResponseReceived: 'Information shared',
  Blocked: 'Closed',
  UnderReview: 'Under review',
};

const formatDate = (value: string) => new Date(value).toLocaleDateString(undefined, { day: 'numeric', month: 'short' });

export function describeInterestMeta(interest: Interest): string {
  return [
    interest.direction === 'Received' ? `Interested in you since ${formatDate(interest.sentOn)}` : `Sent ${formatDate(interest.sentOn)}`,
    interest.otherAge ? `${interest.otherAge}` : null,
    interest.otherCity,
    interest.otherReligion,
    interest.otherOccupation,
  ]
    .filter(Boolean)
    .join(' · ');
}

export function describeInterestNote(interest: Interest): string | undefined {
  return interest.status === 'Accepted'
    ? 'You are connected. Open Chat to start a conversation.'
    : interest.status === 'Declined' && interest.direction === 'Sent'
      ? interestKindDeclineMessage
      : interest.message
        ? `“${interest.message}”`
        : interest.status === 'Pending'
          ? `Waiting for a reply until ${formatDate(interest.expiresOn)}`
          : undefined;
}

export function describeInterestBadges(interest: Interest): string[] {
  return [statusLabels[interest.status], ...(interest.isSentOnBehalf ? ['Sent by matchmaker'] : [])];
}
