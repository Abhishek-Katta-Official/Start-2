export const verificationKeys = {
  all: ['verification'] as const,
  centre: (cacheKey: string) => [...verificationKeys.all, 'centre', cacheKey] as const,
  queue: () => [...verificationKeys.all, 'queue'] as const,
  review: (caseId: string) => [...verificationKeys.all, 'review', caseId] as const,
  audit: (caseId: string) => [...verificationKeys.all, 'audit', caseId] as const,
};
