import type { Matchmaker, ProfileCard, UserAccount } from '@matrimony/api-client';
import { humanize, type DataTableRow } from '@matrimony/ui';
import type { PreferenceAllocations } from '../types/config/PreferenceAllocations';

export const userColumns = ['User', 'Role', 'Phone', 'Preference profile', 'Status'] as const;

export const mapUserNames = (profiles: ProfileCard[] | undefined, matchmakers: Matchmaker[]): ReadonlyMap<string, string> =>
  new Map([...(profiles ?? []).map((profile) => [profile.ownerUserId, profile.displayName] as const), ...matchmakers.map((matchmaker) => [matchmaker.userId, matchmaker.displayName] as const)]);

const tabFilters: Record<string, (user: UserAccount) => boolean> = {
  Staff: (user) => user.role !== 'Member',
  Members: (user) => user.role === 'Member',
  Locked: (user) => user.status === 'Locked',
};

export const filterUsers = (users: UserAccount[] | undefined, tab: string) => (users ?? []).filter((user) => tabFilters[tab]?.(user) ?? true);

export const mapUserRows = (users: UserAccount[], names: ReadonlyMap<string, string>, allocations: PreferenceAllocations, onSelect: (id: string) => void): DataTableRow[] =>
  users.map((user) => ({
    key: user.id,
    cells: [names.get(user.id) ?? 'Not named yet', humanize(user.role), user.phoneNumber, allocations.allocations[user.id] ?? '—', user.status],
    onPress: () => onSelect(user.id),
  }));
