import type { ShortlistItem } from './ShortlistItem';
import type { ShortlistSummary } from './ShortlistSummary';

export interface ShortlistItems {
  shortlist: ShortlistSummary;
  items: ShortlistItem[];
  limit: number;
  hasPaidPlan: boolean;
  totalCount: number;
  page: number;
  pageSize: number;
}
