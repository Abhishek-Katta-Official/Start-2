import { apiUrl } from '../apiUrl';
import { readProtectedFile } from '../request/readProtectedFile';
import { requestJson } from '../requestJson';
import type { VerificationAuditEntry } from '../types/VerificationAuditEntry';
import type { VerificationDecisionRequest } from '../types/VerificationDecisionRequest';
import type { VerificationQueueItem } from '../types/VerificationQueueItem';
import type { VerificationReviewCase } from '../types/VerificationReviewCase';

const adminUrl = (path: string) => apiUrl(`verification/admin${path}`);

export const verificationReviewApi = {
  listQueue: () => requestJson<VerificationQueueItem[]>(adminUrl('/queue')),
  open: (caseId: string) => requestJson<VerificationReviewCase>(adminUrl(`/cases/${caseId}`)),
  claim: (caseId: string) => requestJson<VerificationReviewCase>(adminUrl(`/cases/${caseId}/claim`), { method: 'POST' }),
  readEvidence: (caseId: string, evidenceId: string) => readProtectedFile(adminUrl(`/cases/${caseId}/evidence/${evidenceId}/content`)),
  decide: (caseId: string, request: VerificationDecisionRequest) =>
    requestJson<VerificationReviewCase>(adminUrl(`/cases/${caseId}/decision`), { method: 'POST', body: JSON.stringify(request) }),
  listAudit: (caseId: string) => requestJson<VerificationAuditEntry[]>(adminUrl(`/cases/${caseId}/audit`)),
};
