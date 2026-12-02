export interface MemberSearchQuery {
  text?: string;
  memberType?: string;
  status?: string;
  registeredFrom?: string;
  registeredTo?: string;
  channel?: string;
  sourceCode?: string;
  tenantId?: string;
  branchId?: string;
  primaryManagerUserId?: string;
  tagCode?: string;
  includeTestRecords?: boolean;
  sortBy?: string;
  descending?: boolean;
  page?: number;
  pageSize?: number;
}
