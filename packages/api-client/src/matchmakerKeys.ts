export const matchmakerKeys = {
  all: ['matchmaker-service'] as const,
  service: (cacheKey: string) => [...matchmakerKeys.all, 'service', cacheKey] as const,
  desk: () => [...matchmakerKeys.all, 'desk'] as const,
  deskMembers: (scope: string) => [...matchmakerKeys.desk(), 'members', scope] as const,
  deskMember: (memberUserId: string) => [...matchmakerKeys.desk(), 'member', memberUserId] as const,
  workload: () => [...matchmakerKeys.desk(), 'workload'] as const,
};
