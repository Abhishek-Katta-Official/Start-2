export const tenantKeys = {
  all: ['tenants'] as const,
  lists: () => [...tenantKeys.all, 'list'] as const,
  list: (status: string | null) => [...tenantKeys.lists(), status ?? 'all'] as const,
  details: (tenantId: string) => [...tenantKeys.all, 'details', tenantId] as const,
  records: (tenantId: string, kind: string) => [...tenantKeys.details(tenantId), kind] as const,
};
