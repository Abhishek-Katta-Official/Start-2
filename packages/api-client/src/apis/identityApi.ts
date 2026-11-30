import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { CurrentUser } from '../types/CurrentUser';
import type { OtpChallenge } from '../types/OtpChallenge';
import type { Session } from '../types/Session';

export const identityApi = {
  requestOtp: (phoneNumber: string) =>
    requestJson<OtpChallenge>(apiUrl('identity/otp/request'), { method: 'POST', body: JSON.stringify({ phoneNumber }) }),
  verifyOtp: (challengeId: string, code: string) =>
    requestJson<Session>(apiUrl('identity/otp/verify'), { method: 'POST', body: JSON.stringify({ challengeId, code }) }),
  readCurrentUser: () => requestJson<CurrentUser>(apiUrl('identity/me')),
};
