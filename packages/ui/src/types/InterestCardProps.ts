import type { Interest, InterestAction, InterestActionRequest } from '@matrimony/api-client';
import type { ProfileCardLayout } from './ProfileCardLayout';

export interface InterestCardProps {
  interest: Interest;
  onAct: (interestId: string, action: InterestAction, request?: InterestActionRequest) => void;
  isBusy?: boolean;
  layout?: ProfileCardLayout;
  blockedActions?: readonly InterestAction[];
  blockedReason?: string;
}
