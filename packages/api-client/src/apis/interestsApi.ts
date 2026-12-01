import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { EngagementSettings } from '../types/EngagementSettings';
import type { InterestAction } from '../types/InterestAction';
import type { InterestInbox } from '../types/InterestInbox';
import type { SendInterestRequest } from '../types/SendInterestRequest';

const memberPath = (memberUserId: string | null) => (memberUserId ? `interests/members/${memberUserId}` : 'interests');

export const interestsApi = {
  readInbox: (memberUserId: string | null = null) => requestJson<InterestInbox>(apiUrl(memberPath(memberUserId))),
  send: (body: SendInterestRequest, memberUserId: string | null = null) =>
    requestJson<InterestInbox>(apiUrl(memberPath(memberUserId)), { method: 'POST', body: JSON.stringify(body) }),
  act: (interestId: string, action: InterestAction, memberUserId: string | null = null) =>
    requestJson<InterestInbox>(apiUrl(`${memberPath(memberUserId)}/${interestId}/${action}`), { method: 'POST' }),
  readSettings: () => requestJson<EngagementSettings>(apiUrl('interests/settings')),
  saveSettings: (body: EngagementSettings) =>
    requestJson<EngagementSettings>(apiUrl('interests/settings'), { method: 'PUT', body: JSON.stringify(body) }),
};
