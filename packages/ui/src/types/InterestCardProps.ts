import type { Interest, InterestAction, InterestActionRequest } from '@matrimony/api-client';

export interface InterestCardProps {
  interest: Interest;
  onAct: (interestId: string, action: InterestAction, request?: InterestActionRequest) => void;
  isBusy?: boolean;
}
