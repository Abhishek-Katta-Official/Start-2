import type { Interest, InterestAction } from '@matrimony/api-client';

export interface InterestCardProps {
  interest: Interest;
  onAct: (interestId: string, action: InterestAction) => void;
}
