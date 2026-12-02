import type { MemberDetails } from '@matrimony/api-client';
import { humanize } from '../formatting/humanize';
import type { ActionItem } from '../types/ActionItem';

const tabRules: readonly (readonly [string, string])[] = [
  ['Overview', 'View'],
  ['Linked users', 'ViewUsers'],
  ['Access grants', 'ViewUsers'],
  ['Bureau', 'ViewTenants'],
  ['Relationships', 'View'],
  ['Consents', 'ViewConsents'],
  ['Tags', 'ManageTags'],
  ['History', 'ViewHistory'],
  ['Requests', 'RequestDeletion'],
  ['Merge', 'Merge'],
];

const actionPaths: Readonly<Record<string, string>> = { Activate: 'activate', MarkIncomplete: 'mark-incomplete', Suspend: 'suspend', Reactivate: 'reactivate', Inactivate: 'inactivate' };

export const can = (details: MemberDetails | undefined, operation: string) => details?.allowedOperations.includes(operation) ?? false;

export const listMemberTabs = (details: MemberDetails | undefined) => tabRules.filter(([, operation]) => can(details, operation)).map(([tab]) => tab);

export const mapLifecycleActions = (details: MemberDetails, onAction: (path: string) => void): ActionItem[] => [
  ...details.availableActions.filter((action) => actionPaths[action]).map((action) => ({ label: humanize(action), onPress: () => onAction(actionPaths[action]), variant: 'secondary' as const })),
  ...(can(details, 'Close') && !['Closed', 'Merged'].includes(details.member.status) ? [{ label: 'Close membership', onPress: () => onAction('close'), variant: 'secondary' as const }] : []),
];
