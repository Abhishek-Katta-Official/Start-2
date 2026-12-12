import type { InterestDeclineReason } from './InterestDeclineReason';

export interface InterestDeclineRequest {
  reasonCode?: InterestDeclineReason | null;
  message?: string | null;
}
