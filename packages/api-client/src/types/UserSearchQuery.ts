export interface UserSearchQuery {
  text?: string;
  status?: string;
  isStaff?: boolean;
  page?: number;
  pageSize?: number;
}
