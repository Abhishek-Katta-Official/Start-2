import { profileModerationApi, profilesApi } from '@matrimony/api-client';
import { ActionRow, DataTable, Notice, countLabel, humanize, openDataUrl, shortDate } from '@matrimony/ui';
import type { ModerationListProps } from '../../types/ModerationListProps';
import { RejectionForm } from '../RejectionForm';

export function DocumentModerationList({ moderation }: ModerationListProps) {
  const { documents, run, rejection } = moderation;
  return (
    <>
      {moderation.action.error && <Notice tone="danger" title={moderation.action.error} />}
      <Notice tone="info" title={countLabel(documents.data?.length ?? 0, 'document waiting', 'documents waiting')} message="Documents are private evidence. Approving one does not show it on the profile." />
      <DataTable title="Documents to review" columns={['Type', 'File', 'Uploaded', 'Status']} rows={(documents.data ?? []).map((document) => ({ key: document.id, cells: [humanize(document.documentType), document.fileName, shortDate(document.uploadedOn), document.approvalStatus], onPress: () => rejection.begin(document.id) }))} emptyMessage="No documents waiting." />
      {rejection.rejectingId && (
        <ActionRow actions={[
          { label: 'Open document', onPress: () => run(() => profilesApi.readFile(`profiles/documents/${rejection.rejectingId}/content`).then(openDataUrl)) },
          { label: 'Approve', onPress: () => run(() => profileModerationApi.approveDocument(rejection.rejectingId!).then(rejection.cancel)), variant: 'gold' },
        ]} />
      )}
      {rejection.rejectingId && <RejectionForm rejection={rejection} onSubmit={() => run(() => profileModerationApi.rejectDocument(rejection.rejectingId!, rejection.reason).then(rejection.cancel))} />}
    </>
  );
}
