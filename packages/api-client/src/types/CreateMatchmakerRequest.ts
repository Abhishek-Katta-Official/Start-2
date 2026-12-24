import type { MatchmakerDetailsRequest } from './MatchmakerDetailsRequest';

export interface CreateMatchmakerRequest extends MatchmakerDetailsRequest {
  branchId: string;
  userId: string;
  capacityLimit: number;
}
