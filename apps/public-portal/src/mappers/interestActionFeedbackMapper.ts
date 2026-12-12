import type { InterestAction } from '@matrimony/api-client';

const successMessages: Record<InterestAction, string> = {
  accept: 'Accepted. You are now connected.',
  decline: 'Declined politely',
  withdraw: 'Interest withdrawn',
  remind: 'Reminder sent',
  'request-information': 'Your question was sent',
  'respond-information': 'Your answer was sent',
};

export const describeInterestActionSuccess = (action: InterestAction): string => successMessages[action];
