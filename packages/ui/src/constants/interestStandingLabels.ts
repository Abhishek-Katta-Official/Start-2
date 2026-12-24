import type { InterestStanding } from '@matrimony/api-client';

export const interestStandingLabels: Record<InterestStanding, string> = {
  Sent: 'Interest sent',
  Received: 'Interest received',
  Accepted: 'Connected',
  Declined: 'Interest declined',
};
