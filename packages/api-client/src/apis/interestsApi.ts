import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { EffectiveInterestPolicy } from '../types/EffectiveInterestPolicy';
import type { EngagementSettings } from '../types/EngagementSettings';
import type { InterestAction } from '../types/InterestAction';
import type { InterestActionRequest } from '../types/InterestActionRequest';
import type { InterestConnection } from '../types/InterestConnection';
import type { InterestDeclineRequest } from '../types/InterestDeclineRequest';
import type { InterestDetail } from '../types/InterestDetail';
import type { InterestHistoryEntry } from '../types/InterestHistoryEntry';
import type { InterestInbox } from '../types/InterestInbox';
import type { InterestSummary } from '../types/InterestSummary';
import type { SendInterestRequest } from '../types/SendInterestRequest';

const memberPath = (memberUserId: string | null) => (memberUserId ? `interests/members/${memberUserId}` : 'interests');

export const interestsApi = {
  readInbox: (memberUserId: string | null = null) => requestJson<InterestInbox>(apiUrl(memberPath(memberUserId))),
  readSummary: (memberUserId: string | null = null) => requestJson<InterestSummary>(apiUrl(`${memberPath(memberUserId)}/summary`)),
  readDetail: (interestId: string, memberUserId: string | null = null) =>
    requestJson<InterestDetail>(apiUrl(`${memberPath(memberUserId)}/${interestId}`)),
  readHistory: (interestId: string, memberUserId: string | null = null) =>
    requestJson<InterestHistoryEntry[]>(apiUrl(`${memberPath(memberUserId)}/${interestId}/history`)),
  readEffectivePolicy: (memberUserId: string | null = null) =>
    requestJson<EffectiveInterestPolicy>(apiUrl(`${memberPath(memberUserId)}/policies/effective`)),
  send: (body: SendInterestRequest, memberUserId: string | null = null) =>
    requestJson<InterestDetail>(apiUrl(memberPath(memberUserId)), { method: 'POST', body: JSON.stringify(body) }),
  act: (interestId: string, action: InterestAction, body: InterestActionRequest = {}, memberUserId: string | null = null) =>
    requestJson<InterestDetail>(apiUrl(`${memberPath(memberUserId)}/${interestId}/${action}`), { method: 'POST', body: JSON.stringify(body) }),
  decline: (interestId: string, body: InterestDeclineRequest = {}, memberUserId: string | null = null) =>
    requestJson<InterestDetail>(apiUrl(`${memberPath(memberUserId)}/${interestId}/decline`), { method: 'POST', body: JSON.stringify(body) }),
  listConnections: (memberUserId: string | null = null) =>
    requestJson<InterestConnection[]>(apiUrl(`${memberPath(memberUserId)}/connections`)),
  closeConnection: (connectionId: string, reason: string | null, memberUserId: string | null = null) =>
    requestJson<InterestConnection>(apiUrl(`${memberPath(memberUserId)}/connections/${connectionId}/close`), { method: 'POST', body: JSON.stringify({ reason }) }),
  readSettings: () => requestJson<EngagementSettings>(apiUrl('interests/settings')),
  saveSettings: (body: EngagementSettings) =>
    requestJson<EngagementSettings>(apiUrl('interests/settings'), { method: 'PUT', body: JSON.stringify(body) }),
};
