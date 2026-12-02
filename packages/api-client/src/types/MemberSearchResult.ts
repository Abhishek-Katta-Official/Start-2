import type { MemberListItem } from './MemberListItem';

export interface MemberSearchResult {
  items: MemberListItem[];
  totalCount: number;
  page: number;
  pageSize: number;
}
