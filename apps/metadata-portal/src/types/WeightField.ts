import type { MatchWeights } from '@matrimony/api-client';

export interface WeightField {
  key: keyof MatchWeights;
  label: string;
}
