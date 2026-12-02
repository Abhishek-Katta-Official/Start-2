import type { EducationRecord, MyProfile, ProfileDocument, ProfileVersion } from '@matrimony/api-client';
import { humanize } from '../formatting/humanize';
import { shortDate } from '../formatting/shortDate';
import type { ActionItem } from '../types/ActionItem';
import type { DataTableRow } from '../types/DataTableRow';
import type { ProfileManagement } from '../types/ProfileManagement';

export const sectionColumns = ['Section', 'Weight', 'Complete', 'Missing'] as const;

export const mapSectionRows = (profile: MyProfile): DataTableRow[] =>
  profile.sectionCompletion.map((section) => ({ key: section.section, cells: [section.section, `${section.weight}%`, `${section.percent}%`, section.missingFieldCodes.map((code) => code.split('.')[1]).join(', ') || '—'] }));

export const mapLifecycleActions = (profile: MyProfile, management: ProfileManagement, canRestoreArchived: boolean): ActionItem[] => {
  const { api, run } = management;
  return [
    ...(['Draft', 'Rejected', 'Unpublished'].includes(profile.status) ? [{ label: 'Submit for review', onPress: () => run(api.submit) }] : []),
    ...(profile.status === 'Unpublished' && !profile.isReviewRequired && profile.publishedOn ? [{ label: 'Publish again', onPress: () => run(api.publish), variant: 'gold' as const }] : []),
    ...(profile.status === 'Published' ? [{ label: 'Unpublish', onPress: () => run(() => api.unpublish(null)), variant: 'secondary' as const }] : []),
    ...(profile.status !== 'Archived' ? [{ label: 'Archive', onPress: () => run(api.archive), variant: 'ghost' as const }] : []),
    ...(profile.status === 'Archived' && canRestoreArchived ? [{ label: 'Restore profile', onPress: () => run(api.restoreArchived) }] : []),
  ];
};

export const educationColumns = ['Level', 'Qualification', 'Institution', 'Year', 'Primary'] as const;

export const mapEducationRows = (records: readonly EducationRecord[], onSelect: (record: EducationRecord) => void): DataTableRow[] =>
  records.map((record) => ({ key: record.id, cells: [humanize(record.level), record.qualification ?? '—', record.institution ?? '—', record.isCurrentlyStudying ? 'Studying' : String(record.completionYear ?? '—'), record.isPrimary ? 'Primary' : ''], onPress: () => onSelect(record) }));

export const versionColumns = ['Version', 'Change', 'Section', 'When', 'Status'] as const;

export const mapVersionRows = (versions: readonly ProfileVersion[], onSelect: (version: ProfileVersion) => void): DataTableRow[] =>
  versions.map((version) => ({ key: String(version.versionNumber), cells: [`v${version.versionNumber}`, humanize(version.changeType), version.changedSection ?? '—', shortDate(version.changedOn), version.isCurrent ? 'Current' : version.isPublished ? 'Published' : ''], onPress: () => onSelect(version) }));

export const documentColumns = ['Type', 'File', 'Uploaded', 'Reason', 'Status'] as const;

export const mapDocumentRows = (documents: readonly ProfileDocument[], onSelect: (document: ProfileDocument) => void): DataTableRow[] =>
  documents.map((document) => ({ key: document.id, cells: [humanize(document.documentType), document.fileName, shortDate(document.uploadedOn), document.rejectionReason ?? '—', document.approvalStatus], onPress: () => onSelect(document) }));
