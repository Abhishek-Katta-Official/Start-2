import type { VerificationAuditEntry, VerificationDecisionRequest, VerificationQueueItem, VerificationReviewCase } from '@matrimony/api-client';
import { humanize, shortDate } from '@matrimony/ui';
import { checkAuditLabels } from '../constants/checkAuditLabels';
import { checkDecisions } from '../constants/checkDecisions';
import type { CheckDecisionFormValues } from '../types/forms/CheckDecisionFormValues';

export const checkQueueColumns = ['Member', 'Check', 'On the profile', 'Sent', 'Reviewer', 'Status'] as const;

export const checkAuditColumns = ['When', 'Who', 'What'] as const;

export const mapCheckQueueRows = (items: readonly VerificationQueueItem[], onSelect: (id: string) => void) =>
  items.map((item) => ({ key: item.id, cells: [item.memberName, item.title, item.claimValue, shortDate(item.submittedOn), item.reviewerName ?? 'Nobody yet', humanize(item.status)], onPress: () => onSelect(item.id) }));

export const mapCheckAuditRows = (entries: readonly VerificationAuditEntry[]) =>
  entries.map((entry, index) => ({ key: `${entry.occurredOn}-${index}`, cells: [new Date(entry.occurredOn).toLocaleString(), entry.actorName ?? 'System', checkAuditLabels[entry.action] + (entry.action === 'case.decided' && entry.code ? `: ${humanize(entry.code)}` : '')] }));

export const mapCheckDecisionForm = (): CheckDecisionFormValues => ({ decision: ['Approve the check'], reason: [], notes: '' });

export const needsReason = (values: CheckDecisionFormValues) => checkDecisions[values.decision[0]] !== 'Approve';

export const mapCheckDecisionRequest = (values: CheckDecisionFormValues, file: VerificationReviewCase): VerificationDecisionRequest => ({
  decision: checkDecisions[values.decision[0]],
  reasonCode: needsReason(values) ? file.reasons.find((reason) => reason.memberMessage === values.reason[0])?.code ?? null : null,
  notes: values.notes.trim() || null,
});

export const describeReviewHistory = (file: VerificationReviewCase) =>
  file.reviews.map((review) => [`${shortDate(review.reviewedOn)}: ${humanize(review.decision)}`, review.reviewerName, review.reasonMessage, review.restrictedNotes ? `Note: ${review.restrictedNotes}` : null].filter(Boolean).join(' · '));
