import type { Interest } from './Interest';
import type { InterestDeclineReason } from './InterestDeclineReason';
import type { InterestConnection } from './InterestConnection';
import type { InterestHistoryEntry } from './InterestHistoryEntry';
import type { InterestMessage } from './InterestMessage';
import type { InterestNextActions } from './InterestNextActions';

export interface InterestDetail {
  interest: Interest;
  messages: InterestMessage[];
  history: InterestHistoryEntry[];
  replyMessage: string | null;
  declineReasonCode: InterestDeclineReason | null;
  connection: InterestConnection | null;
  nextActions: InterestNextActions;
}
