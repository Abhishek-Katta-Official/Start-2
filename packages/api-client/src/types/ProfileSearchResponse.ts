import type { ProfileCard } from './ProfileCard';

export interface ProfileSearchResponse {
  items: ProfileCard[];
  totalCount: number;
  page: number;
  pageSize: number;
}
