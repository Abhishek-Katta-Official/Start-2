import type { MatchmakerActionOption } from '@matrimony/api-client';

export interface MatchmakerActionChoicesProps {
  actions: readonly MatchmakerActionOption[];
  selected: readonly string[];
  onChange: (selected: string[]) => void;
}
