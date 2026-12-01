import type { ShortlistEntry } from './ShortlistEntry';

export interface Shortlist {
  items: ShortlistEntry[];
  limit: number;
  hasPaidPlan: boolean;
}
