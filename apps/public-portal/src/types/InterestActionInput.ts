import type { InterestAction, InterestActionRequest } from '@matrimony/api-client';

export interface InterestActionInput {
  interestId: string;
  action: InterestAction;
  request?: InterestActionRequest;
}
