import type { InterestSummary } from '@matrimony/api-client';
import type { ReplyBacklogNotice } from '../types/ReplyBacklogNotice';

const describePause = (summary: InterestSummary): string =>
  summary.isSendingPaused
    ? `Sending new interests is paused. Reply to your waiting interests first (${summary.overdueReplyCount} waiting more than ${summary.replyNudgeAfterDays} days).`
    : 'A quick reply, even a polite decline, helps everyone move forward.';

export const mapReplyBacklogNotice = (summary: InterestSummary | undefined): ReplyBacklogNotice | null =>
  summary && (summary.awaitingReplyCount ?? 0) > 0
    ? {
        title: `${summary.awaitingReplyCount} ${summary.awaitingReplyCount === 1 ? 'interest is' : 'interests are'} waiting for your reply`,
        message: describePause(summary),
        isPaused: summary.isSendingPaused,
      }
    : null;
