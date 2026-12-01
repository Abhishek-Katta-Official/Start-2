import type { FieldChange } from '@matrimony/api-client';
import { colors } from '@matrimony/config';
import type { DataTableRow, InfoCardProps } from '@matrimony/ui';
import { describeSection } from '../helpers/describeSection';
import { formatWhen } from '../helpers/formatWhen';
import { openMember } from '../helpers/openMember';
import { startOfToday } from '../helpers/startOfToday';
import { toFormKey } from '../helpers/toFormKey';
import type { MemberDirectoryEntry } from '../types/MemberDirectoryEntry';
import type { Workspace } from '../types/Workspace';

const isToday = (change: FieldChange) => change.changedOn >= startOfToday();

export const mapWorkspaceCards = (view: Workspace): InfoCardProps[] => [
  { title: 'Drafts to finish', value: String(view.members.filter((entry) => entry.profileStatus === null || entry.profileStatus === 'Draft').length), description: 'Profiles started but not yet submitted.', accentColor: colors.gold },
  { title: 'Missing fields', value: String(view.members.filter((entry) => entry.completion < 100).length), description: 'Members with incomplete mandatory sections.', accentColor: colors.warning },
  { title: 'Verification queue', value: String(view.queue.data?.length ?? 0), description: 'Submitted profiles waiting for review.', accentColor: colors.info },
  { title: 'Interests to answer', value: String(view.interestsToAnswer), description: 'Received by your assisted members.', accentColor: colors.accentSapphire },
  { title: 'Edits today', value: String((view.myEdits.data ?? []).filter(isToday).length), description: 'Field changes you saved today.', accentColor: colors.success },
  { title: 'Follow-ups due', value: '—', description: 'Calls and family meetings arrive with CRM follow-ups.', accentColor: colors.danger },
];

const latestPerMember = (changes: FieldChange[]) =>
  changes.filter((change, index) => changes.findIndex((other) => other.subjectUserId === change.subjectUserId) === index).slice(0, 8);

export const mapRecentWork = (changes: FieldChange[] | undefined, members: MemberDirectoryEntry[]): DataTableRow[] =>
  latestPerMember(changes ?? []).map((change) => {
    const entry = members.find((member) => member.userId === change.subjectUserId);
    return {
      key: change.id,
      cells: [entry ? `${entry.code} · ${entry.name}` : 'Member', describeSection(toFormKey(change)), formatWhen(change.changedOn), entry?.displayStatus ?? '—'],
      onPress: () => openMember(change.subjectUserId),
    };
  });

export const describeWorkspaceOverline = (view: Workspace) =>
  view.directory.bureau.myMatchmaker
    ? `${view.directory.bureau.branches.find((branch) => branch.id === view.directory.bureau.myMatchmaker?.branchId)?.name ?? 'My'} branch · ${view.directory.bureau.myMatchmaker.displayName}`
    : 'All branches';
