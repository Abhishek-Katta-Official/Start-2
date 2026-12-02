import type { MemberListItem, MemberSearchQuery, MemberTag } from '@matrimony/api-client';
import { humanize, shortDate, type BureauNames, type DataTableRow } from '@matrimony/ui';
import type { MembershipFilterValues } from '../types/forms/MembershipFilterValues';

export const membershipColumns = ['Member number', 'Type', 'Source', 'Branch', 'Registered', 'Status'] as const;

export const membershipStatuses = ['Any', 'Pending', 'Incomplete', 'Active', 'Inactive', 'Suspended', 'ClosureRequested', 'DeletionRequested', 'Closed', 'Merged'];

export const membershipTypes = ['Any', 'Individual', 'FamilyManaged', 'BureauCreated'];

export const membershipSorts = ['Newest', 'Oldest', 'Member number', 'Status'];

export const emptyMembershipFilters: MembershipFilterValues = { text: '', status: 'Any', memberType: 'Any', branch: 'Any', tag: 'Any', sortBy: 'Newest' };

const sortFor = (sort: string) =>
  sort === 'Oldest' ? { sortBy: 'registeredOn', descending: false } : sort === 'Member number' ? { sortBy: 'memberNumber', descending: false } : sort === 'Status' ? { sortBy: 'status', descending: false } : { sortBy: 'registeredOn', descending: true };

const anyToUndefined = (value: string) => (value === 'Any' ? undefined : value);

export const mapMembershipQuery = (values: MembershipFilterValues, text: string, page: number, names: BureauNames, tags: readonly MemberTag[]): MemberSearchQuery => ({
  text: text.trim() || undefined,
  status: anyToUndefined(values.status),
  memberType: anyToUndefined(values.memberType),
  branchId: names.branches.find((branch) => branch.name === values.branch)?.id,
  tagCode: tags.find((tag) => tag.name === values.tag)?.code,
  page,
  pageSize: 20,
  ...sortFor(values.sortBy),
});

export const mapMembershipRows = (items: readonly MemberListItem[], names: BureauNames, onOpen: (item: MemberListItem) => void): DataTableRow[] =>
  items.map((item) => ({
    key: item.id,
    cells: [item.memberNumber, humanize(item.memberType), item.sourceCode ? humanize(item.sourceCode.toLowerCase()) : '—', names.branchName(item.branchId), shortDate(item.registeredOn), humanize(item.status)],
    onPress: () => onOpen(item),
  }));
