import type { Interest } from '@matrimony/api-client';
import type { InterestActionOption } from '../types/InterestActionOption';

export function listInterestActions(interest: Interest): InterestActionOption[] {
  return interest.status !== 'Pending'
    ? []
    : interest.direction === 'Received'
      ? [
          { action: 'accept', label: 'Accept', variant: 'gold' },
          { action: 'decline', label: 'Decline', variant: 'ghost' },
        ]
      : [{ action: 'withdraw', label: 'Withdraw', variant: 'ghost' }];
}
