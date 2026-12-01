import type { UserSummary } from './UserSummary';

export interface UserPage {
  items: UserSummary[];
  totalCount: number;
  page: number;
  pageSize: number;
}
