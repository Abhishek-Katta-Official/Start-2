import type { InterestAction } from '@matrimony/api-client';
import type { EngagementPermission } from '../types/EngagementPermission';

const sendActions: readonly InterestAction[] = ['withdraw', 'remind', 'request-information'];

const answerActions: readonly InterestAction[] = ['accept', 'decline', 'respond-information'];

export const mapEngagementPermission = (allowed: readonly string[]): EngagementPermission => {
  const canSend = allowed.includes('interest.send');
  const canAnswer = allowed.includes('interest.answer');
  return { canSend, canAnswer, canShortlist: allowed.includes('shortlist.manage'), blockedActions: [...(canSend ? [] : sendActions), ...(canAnswer ? [] : answerActions)] };
};
