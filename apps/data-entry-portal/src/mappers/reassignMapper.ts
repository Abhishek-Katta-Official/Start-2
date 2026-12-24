import type { DeskMember, Matchmaker } from '@matrimony/api-client';

export const listReassignTargets = (matchmakers: Matchmaker[], member: DeskMember) => {
  const branchId = matchmakers.find((matchmaker) => matchmaker.id === member.matchmakerId)?.branchId;
  return matchmakers.filter((matchmaker) => matchmaker.id !== member.matchmakerId && (!branchId || matchmaker.branchId === branchId));
};

export const describeReassignTarget = (matchmaker: Matchmaker) => (matchmaker.hasRoom ? matchmaker.displayName : `${matchmaker.displayName} (no room right now)`);
