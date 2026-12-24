import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { ActionRow, DataTable, FormCard, Notice, StatusPill, humanize } from '@matrimony/ui';
import { useCheckReview } from '../../hooks/useCheckReview';
import { checkAuditColumns, describeReviewHistory, mapCheckAuditRows } from '../../mappers/checkReviewMapper';
import type { CheckReviewPanelProps } from '../../types/CheckReviewPanelProps';
import { CheckDecisionForm } from './CheckDecisionForm';
import { CheckEvidence } from './CheckEvidence';

export function CheckReviewPanel({ caseId, onClose }: CheckReviewPanelProps) {
  const review = useCheckReview(caseId);
  const file = review.file;
  return (
    <>
      <ActionRow actions={[{ label: 'Back to the queue', onPress: onClose, variant: 'ghost' }]} />
      {review.error && <Notice tone="danger" title={review.error} />}
      {review.isPending && <ActivityIndicator color={colors.primary} />}
      {file && (
        <>
          <FormCard overline={file.case.caseNumber} title={`${file.case.title}: ${file.case.claimValue}`} subtitle={`${file.case.memberName} · what others will read when approved: ${file.scopeStatement}`}>
            <StatusPill label={humanize(file.case.status)} />
            {file.appealDescription && <Notice tone="warning" title="The member asked for a second review" message={file.appealDescription} />}
            {file.reviews.length > 0 && <Notice tone="info" title="Earlier decisions" items={describeReviewHistory(file)} />}
            <CheckEvidence file={file} review={review} />
          </FormCard>
          {file.isAssignedToMe && <CheckDecisionForm file={file} review={review} />}
          {review.audit.length > 0 && <DataTable title="Who did what" columns={checkAuditColumns} rows={mapCheckAuditRows(review.audit)} hasStatusColumn={false} />}
        </>
      )}
    </>
  );
}
