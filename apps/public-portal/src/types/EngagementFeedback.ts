import type { NoticeTone } from '@matrimony/ui';

export interface EngagementFeedback {
  tone: NoticeTone;
  title: string;
  canUpgrade: boolean;
}
