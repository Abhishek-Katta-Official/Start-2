import type { PopupPhase } from '@matrimony/ui';

export interface LoaderStatusProps {
  phase: PopupPhase;
  messages: readonly string[];
  isReducedMotion: boolean;
  onRetry?: () => void;
}