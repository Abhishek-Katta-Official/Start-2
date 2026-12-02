import { apiUrl } from '../apiUrl';
import { requestJson } from '../requestJson';
import type { OnboardingCase } from '../types/OnboardingCase';
import type { OnboardingCaseSummary } from '../types/OnboardingCaseSummary';

const post = (body: object = {}) => ({ method: 'POST', body: JSON.stringify(body) });
const member = (userId: string, path = '') => apiUrl(`onboarding/members/${userId}${path}`);

export const onboardingApi = {
  readMine: () => requestJson<OnboardingCase>(apiUrl('onboarding/me')),
  startMine: () => requestJson<OnboardingCase>(apiUrl('onboarding/me/start'), post()),
  submitMine: () => requestJson<OnboardingCase>(apiUrl('onboarding/me/submit'), post()),
  listCases: (status?: string) => requestJson<OnboardingCaseSummary[]>(apiUrl(`onboarding/cases${status ? `?status=${status}` : ''}`)),
  read: (userId: string) => requestJson<OnboardingCase>(member(userId)),
  start: (userId: string, channel: string) => requestJson<OnboardingCase>(member(userId, '/start'), post({ channel })),
  submit: (userId: string) => requestJson<OnboardingCase>(member(userId, '/submit'), post()),
  assign: (userId: string, assigneeUserId: string) => requestJson<OnboardingCase>(member(userId, '/assign'), post({ assigneeUserId })),
  overrideStep: (userId: string, stepCode: string, reason: string) => requestJson<OnboardingCase>(member(userId, '/override'), post({ stepCode, reason })),
  cancel: (userId: string, reason: string) => requestJson<OnboardingCase>(member(userId, '/cancel'), post({ reason })),
  approve: (userId: string) => requestJson<OnboardingCase>(member(userId, '/approve'), post()),
  reject: (userId: string, reason: string) => requestJson<OnboardingCase>(member(userId, '/reject'), post({ reason })),
};
