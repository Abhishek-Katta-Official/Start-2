import type { MemberAccount, ProfileCard } from '@matrimony/api-client';
import { describeMemberStatus } from '../helpers/describeMemberStatus';
import { memberCode } from '../helpers/memberCode';
import type { BureauDirectory } from '../types/BureauDirectory';
import type { MemberDirectoryEntry } from '../types/MemberDirectoryEntry';

export const mapDirectoryEntry = (account: MemberAccount, profile: ProfileCard | undefined, bureau: BureauDirectory): MemberDirectoryEntry => {
  const branchName = bureau.branches.find((branch) => branch.id === account.branchId)?.name ?? null;
  return {
    userId: account.userId,
    accountId: account.id,
    code: memberCode(account.id, branchName),
    name: profile?.displayName ?? 'Profile not started',
    completion: profile?.completionPercent ?? 0,
    profileStatus: profile?.status ?? null,
    accountStatus: account.status,
    displayStatus: describeMemberStatus(account, profile),
    matchmakerId: account.matchmakerId,
    matchmakerName: bureau.matchmakers.find((matchmaker) => matchmaker.id === account.matchmakerId)?.displayName ?? '—',
    branchName,
  };
};

export const mapDirectory = (accounts: MemberAccount[] | undefined, profiles: ProfileCard[] | undefined, bureau: BureauDirectory) =>
  (accounts ?? []).map((account) => mapDirectoryEntry(account, profiles?.find((profile) => profile.ownerUserId === account.userId), bureau));

export const mapStaffNames = (bureau: BureauDirectory): ReadonlyMap<string, string> =>
  new Map(bureau.matchmakers.map((matchmaker) => [matchmaker.userId, matchmaker.displayName]));
