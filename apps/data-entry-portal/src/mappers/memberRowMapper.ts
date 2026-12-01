import type { DataTableRow } from '@matrimony/ui';
import { openMember } from '../helpers/openMember';
import type { MemberDirectoryEntry } from '../types/MemberDirectoryEntry';

export const memberColumns = ['Member code', 'Name', 'Completion', 'Matchmaker', 'Status'] as const;

export const mapMemberRows = (entries: MemberDirectoryEntry[]): DataTableRow[] =>
  entries.map((entry) => ({
    key: entry.userId,
    cells: [entry.code, entry.name, `${entry.completion}%`, entry.matchmakerName, entry.displayStatus],
    onPress: () => openMember(entry.userId),
  }));
