import type { InterestAction } from '@matrimony/api-client';
import type { InterestActionOption } from '../types/InterestActionOption';

const interestActionOptions: Record<InterestAction, InterestActionOption> = {
  accept: { action: 'accept', label: 'Accept', variant: 'gold' },
  decline: { action: 'decline', label: 'Decline', variant: 'ghost' },
  withdraw: { action: 'withdraw', label: 'Withdraw', variant: 'ghost' },
  remind: { action: 'remind', label: 'Send a reminder', variant: 'secondary' },
  'request-information': { action: 'request-information', label: 'Ask for more information', variant: 'secondary' },
  'respond-information': { action: 'respond-information', label: 'Answer their question', variant: 'gold' },
};

export const mapInterestActionOption = (action: InterestAction): InterestActionOption => interestActionOptions[action];
