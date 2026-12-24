import type { Interest, InterestAction } from '@matrimony/api-client';

export interface AssistedInterestListProps {
  title: string;
  subtitle: string;
  interests: Interest[];
  onAct: (interestId: string, action: InterestAction) => void;
  blockedActions: readonly InterestAction[];
}
