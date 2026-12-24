import { ActionRow, Notice } from '@matrimony/ui';
import type { CheckReviewProps } from '../../types/CheckReviewProps';

export function CheckEvidence({ file, review }: CheckReviewProps) {
  const documents = file.evidence.filter((document) => !document.isDeleted);
  return !['Submitted', 'InReview', 'Appealed'].includes(file.case.status) ? null : !file.isAssignedToMe ? (
    <>
      <Notice tone="info" title={file.case.reviewerName ? `${file.case.reviewerName} is reviewing this` : 'Start the review to open the documents'} message="Every opening of a document is recorded with your name." />
      {!review.isBusy && <ActionRow actions={[{ label: 'Start review', onPress: review.claim, variant: 'gold' }]} />}
    </>
  ) : (
    <>
      <Notice tone="info" title="Accepted documents" message={file.acceptedEvidence.join(', ')} />
      <ActionRow actions={documents.map((document) => ({ label: `Open ${document.fileName}${file.openedEvidenceIds.includes(document.id) ? ' (opened)' : ''}`, onPress: () => review.openEvidence(document.id), variant: 'secondary' }))} />
    </>
  );
}
