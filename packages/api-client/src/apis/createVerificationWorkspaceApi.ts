import { apiUrl } from '../apiUrl';
import { requestForm } from '../request/requestForm';
import { requestJson } from '../requestJson';
import type { UploadFile } from '../types/UploadFile';
import type { VerificationCase } from '../types/VerificationCase';
import type { VerificationCentre } from '../types/VerificationCentre';

const post = (body?: object) => ({ method: 'POST', body: body ? JSON.stringify(body) : undefined });

export const createVerificationWorkspaceApi = (base: string) => {
  const url = (path = '') => apiUrl(`${base}${path}`);
  return {
    open: () => requestJson<VerificationCentre>(url()),
    request: (typeCode: string, policyVersion: string) => requestJson<VerificationCase>(url('/cases'), post({ typeCode, hasConsent: true, policyVersion })),
    addEvidence: (caseId: string, file: UploadFile, fileName: string) => requestForm<VerificationCase>(url(`/cases/${caseId}/evidence`), file, fileName),
    removeEvidence: (caseId: string, evidenceId: string) => requestJson<VerificationCase>(url(`/cases/${caseId}/evidence/${evidenceId}`), { method: 'DELETE' }),
    submit: (caseId: string) => requestJson<VerificationCase>(url(`/cases/${caseId}/submit`), post()),
    withdraw: (caseId: string) => requestJson<VerificationCase>(url(`/cases/${caseId}/withdraw`), post()),
    appeal: (caseId: string, description: string) => requestJson<VerificationCase>(url(`/cases/${caseId}/appeal`), post({ description })),
  };
};
