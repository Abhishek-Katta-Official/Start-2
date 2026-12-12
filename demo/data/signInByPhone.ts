import { callApi } from './callApi';

interface Challenge {
  challengeId: string;
  developmentCode: string | null;
}

export interface DemoSession {
  accessToken: string;
  user: { userId: string; displayName: string | null };
}

export async function signInByPhone(phoneNumber: string): Promise<DemoSession> {
  const challenge = await callApi<Challenge>('identity/otp/request', { method: 'POST', body: { phoneNumber } });
  return callApi<DemoSession>('identity/otp/verify', { method: 'POST', body: { challengeId: challenge.challengeId, code: challenge.developmentCode } });
}
