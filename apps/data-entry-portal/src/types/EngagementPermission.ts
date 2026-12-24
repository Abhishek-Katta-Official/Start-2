import type { InterestAction } from '@matrimony/api-client';

export interface EngagementPermission {
  canSend: boolean;
  canAnswer: boolean;
  canShortlist: boolean;
  blockedActions: InterestAction[];
}
