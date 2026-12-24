import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { MatchmakerPermissionRequest } from '../types/MatchmakerPermissionRequest';
import type { MatchmakerProposalAnswer } from '../types/MatchmakerProposalAnswer';
import type { MatchmakerService } from '../types/MatchmakerService';

export const createMatchmakerServiceApi = (base: string) => {
  const send = (method: string, path: string, body?: object) => requestJson<MatchmakerService>(apiUrl(`${base}${path}`), { method, body: body ? JSON.stringify(body) : undefined });
  return {
    read: () => requestJson<MatchmakerService>(apiUrl(base)),
    savePermission: (request: MatchmakerPermissionRequest) => send('PUT', '/permission', request),
    withdrawPermission: () => send('DELETE', '/permission'),
    requestChange: (reason: string) => send('POST', '/change-request', { reason }),
    answerProposal: (proposalId: string, answer: MatchmakerProposalAnswer) => send('POST', `/proposals/${proposalId}/answer`, answer),
  };
};
