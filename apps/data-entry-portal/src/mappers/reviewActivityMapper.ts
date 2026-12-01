import type { FieldChange } from '@matrimony/api-client';
import { colors } from '@matrimony/config';
import type { DataTableRow, InfoCardProps } from '@matrimony/ui';
import { formatWhen } from '../helpers/formatWhen';
import { openMember } from '../helpers/openMember';
import type { MemberDirectoryEntry } from '../types/MemberDirectoryEntry';

export const mapReviewCards = (queueCount: number, approved: number, rejected: number): InfoCardProps[] => [
  { title: 'In queue', value: String(queueCount), description: 'Waiting for a verifier.', accentColor: colors.warning },
  { title: 'Approved today', value: String(approved), description: 'Profiles published today.', accentColor: colors.success },
  { title: 'Needs information', value: String(rejected), description: 'Sent back to the member today.', accentColor: colors.danger },
];

export const mapReviewRows = (changes: FieldChange[], members: MemberDirectoryEntry[]): DataTableRow[] =>
  changes.map((change) => ({
    key: change.id,
    cells: [members.find((member) => member.userId === change.subjectUserId)?.name ?? 'Member', 'Profile review', formatWhen(change.changedOn), change.newValue === 'Published' ? 'Approved' : 'Rejected'],
    onPress: () => openMember(change.subjectUserId),
  }));
