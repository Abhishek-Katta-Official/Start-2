export const branchKeys = {
  all: ['branches'] as const,
  finder: () => [...branchKeys.all, 'finder'] as const,
  desk: () => [...branchKeys.all, 'desk'] as const,
  deskBranch: (branchId: string) => [...branchKeys.desk(), branchId] as const,
  moves: (isOpenOnly: boolean) => [...branchKeys.all, 'moves', isOpenOnly] as const,
  memberMoves: (memberUserId?: string) => [...branchKeys.all, 'member-moves', memberUserId ?? 'mine'] as const,
  matchmakers: (branchId: string) => [...branchKeys.all, 'matchmakers', branchId] as const,
  matchmakerHistory: (matchmakerId: string) => [...branchKeys.all, 'matchmaker-history', matchmakerId] as const,
};
