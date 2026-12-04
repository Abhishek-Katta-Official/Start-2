import type { PreferenceChange, PreferenceCriterion, PreferenceField, PreferenceSet, PreferenceVersion } from '@matrimony/api-client';
import { humanize } from '../formatting/humanize';
import { shortDate } from '../formatting/shortDate';
import type { ActionItem } from '../types/ActionItem';
import type { DataTableRow } from '../types/DataTableRow';
import type { PreferenceManagement } from '../types/PreferenceManagement';

export const preferenceVersionColumns = ['Version', 'Change', 'Summary', 'Published', 'Status'] as const;

export const preferenceHistoryColumns = ['When', 'Field', 'Action', 'By', 'Reason'] as const;

export const mapPreferenceVersionRows = (versions: readonly PreferenceVersion[], onSelect: (version: PreferenceVersion) => void): DataTableRow[] =>
  versions.map((version) => ({ key: String(version.versionNumber), cells: [`v${version.versionNumber}`, humanize(version.changeType), version.changeSummary ?? '—', shortDate(version.publishedOn), version.isCurrent ? 'Current' : humanize(version.status)], onPress: () => onSelect(version) }));

export const mapPreferenceHistoryRows = (changes: readonly PreferenceChange[]): DataTableRow[] =>
  changes.map((change) => ({ key: change.id, cells: [shortDate(change.changedOn), change.fieldCode === 'SET' ? 'Preference set' : change.fieldCode, change.action, humanize(change.changeSource), change.reason ?? '—'] }));

export const listSectionFields = (fields: readonly PreferenceField[], section: string) =>
  fields.filter((field) => field.section === section && field.visible && field.enabled).sort((first, second) => first.displayOrder - second.displayOrder);

export const findFieldCriterion = (criteria: readonly PreferenceCriterion[], field: PreferenceField) =>
  criteria.find((criterion) => criterion.fieldCode === field.code && criterion.matchMode !== 'Excluded') ?? criteria.find((criterion) => criterion.fieldCode === field.code);

export const describePreferenceIssues = (preference: PreferenceSet) => preference.issues.filter((issue) => issue.isBlocking).map((issue) => issue.message);

export const mapPreferenceLifecycleActions = (preference: PreferenceSet, management: PreferenceManagement): ActionItem[] => [
  ...(preference.status !== 'Archived' && (preference.hasUnpublishedChanges || preference.status !== 'Active') ? [{ label: management.action.isBusy ? 'Working…' : 'Activate', onPress: () => management.activate(false), variant: 'gold' as const }] : []),
  ...(management.confirmation ? [{ label: 'Confirm stricter criteria and activate', onPress: () => management.activate(true), variant: 'gold' as const }] : []),
  ...(preference.status === 'Active' ? [{ label: 'Pause', onPress: () => management.run(management.api.pause), variant: 'ghost' as const }, { label: 'Confirm still current', onPress: () => management.run(management.api.confirm), variant: 'ghost' as const }] : []),
  ...(preference.status === 'Archived' ? [{ label: 'Restore', onPress: () => management.run(management.api.restore) }] : [{ label: 'Archive', onPress: () => management.run(management.api.archive), variant: 'ghost' as const }]),
];
