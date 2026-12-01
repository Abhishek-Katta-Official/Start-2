import type { EngagementFeedback } from './EngagementFeedback';

export interface Engagement {
  isComposing: boolean;
  message: string;
  isBusy: boolean;
  feedback: EngagementFeedback | null;
  changeMessage: (message: string) => void;
  compose: () => void;
  cancel: () => void;
  shortlist: () => void;
  send: () => void;
}
