import type { MemberDirectoryEntry } from '../types/MemberDirectoryEntry';

type MemberFilter = (entry: MemberDirectoryEntry, myMatchmakerId: string | undefined) => boolean;

const tabFilters: Record<string, MemberFilter> = {
  'Assigned to me': (entry, myMatchmakerId) => !!myMatchmakerId && entry.matchmakerId === myMatchmakerId,
  Drafts: (entry) => entry.profileStatus === null || entry.profileStatus === 'Draft',
  'Missing fields': (entry) => entry.completion < 100,
  Inactive: (entry) => entry.accountStatus === 'Inactive',
};

const matchesSearch = (entry: MemberDirectoryEntry, search: string) =>
  `${entry.code} ${entry.name}`.toLowerCase().includes(search.trim().toLowerCase());

export const filterMembers = (entries: MemberDirectoryEntry[], tab: string, search: string, myMatchmakerId: string | undefined) =>
  entries.filter((entry) => (tabFilters[tab]?.(entry, myMatchmakerId) ?? true) && matchesSearch(entry, search));
