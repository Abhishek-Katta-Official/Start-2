import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { AcceptedResponse } from '../types/AcceptedResponse';
import type { CurrentUser } from '../types/CurrentUser';
import type { OtpChallenge } from '../types/OtpChallenge';
import type { RegisteredUser } from '../types/RegisteredUser';
import type { Session } from '../types/Session';
import type { VerificationChallenge } from '../types/VerificationChallenge';

const post = (body: object = {}) => ({ method: 'POST', body: JSON.stringify(body) });

export const identityApi = {
  registerDependent: (displayName: string) => requestJson<RegisteredUser>(apiUrl('identity/dependents'), post({ displayName })),
  requestOtp: (phoneNumber: string) => requestJson<OtpChallenge>(apiUrl('identity/otp/request'), post({ phoneNumber })),
  verifyOtp: (challengeId: string, code: string) => requestJson<Session>(apiUrl('identity/otp/verify'), post({ challengeId, code })),
  login: (identifier: string, password: string) => requestJson<Session>(apiUrl('identity/login'), post({ identifier, password })),
  register: (displayName: string, identifier: string, password: string, acceptTerms: boolean) =>
    requestJson<VerificationChallenge>(apiUrl('identity/register'), post({ displayName, identifier, password, acceptTerms })),
  verifyRegistration: (challengeId: string, code: string) => requestJson<Session>(apiUrl('identity/register/verify'), post({ challengeId, code })),
  resendRegistration: (challengeId: string) => requestJson<VerificationChallenge>(apiUrl('identity/register/resend'), post({ challengeId })),
  forgotPassword: (identifier: string) => requestJson<AcceptedResponse>(apiUrl('identity/password/forgot'), post({ identifier })),
  resetPassword: (challengeId: string, code: string, newPassword: string) =>
    requestJson<AcceptedResponse>(apiUrl('identity/password/reset'), post({ challengeId, code, newPassword })),
  changePassword: (currentPassword: string | null, newPassword: string) =>
    requestJson<AcceptedResponse>(apiUrl('identity/password/change'), post({ currentPassword, newPassword })),
  logout: () => requestJson<AcceptedResponse>(apiUrl('identity/logout'), post()),
  logoutEverywhere: () => requestJson<AcceptedResponse>(apiUrl('identity/logout-all'), post()),
  readCurrentUser: () => requestJson<CurrentUser>(apiUrl('identity/me')),
};
