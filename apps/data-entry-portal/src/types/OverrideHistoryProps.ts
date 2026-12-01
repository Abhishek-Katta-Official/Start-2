import type { MatchOverride } from '@matrimony/api-client';

export interface OverrideHistoryProps {
  overrides: MatchOverride[];
  onUndo: (id: string) => void;
}
