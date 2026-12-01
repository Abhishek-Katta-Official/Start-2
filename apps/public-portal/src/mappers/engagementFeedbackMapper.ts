import { ApiError } from '@matrimony/api-client';
import { describeError } from '@matrimony/ui';
import type { EngagementFeedback } from '../types/EngagementFeedback';

const upgradeCodes = ['interest.upgrade_required', 'shortlist.upgrade_required'];

const mapError = (error: Error): EngagementFeedback => ({
  tone: error instanceof ApiError && upgradeCodes.includes(error.code ?? '') ? 'warning' : 'danger',
  title: describeError(error) ?? 'Something went wrong.',
  canUpgrade: error instanceof ApiError && upgradeCodes.includes(error.code ?? ''),
});

export const mapEngagementFeedback = (
  sent: { isSuccess: boolean; error: Error | null },
  shortlisted: { isSuccess: boolean; error: Error | null },
): EngagementFeedback | null =>
  sent.error
    ? mapError(sent.error)
    : shortlisted.error
      ? mapError(shortlisted.error)
      : sent.isSuccess
        ? { tone: 'success', title: 'Interest sent. You will be notified when they reply.', canUpgrade: false }
        : shortlisted.isSuccess
          ? { tone: 'success', title: 'Added to your shortlist. Only you can see it.', canUpgrade: false }
          : null;
