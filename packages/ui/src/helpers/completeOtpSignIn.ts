import { identityApi, type OtpChallenge, type Session } from '@matrimony/api-client';
import { acceptSession } from './acceptSession';

export async function completeOtpSignIn(challenge: OtpChallenge, code: string, audience: 'member' | 'staff'): Promise<Session> {
  return acceptSession(await identityApi.verifyOtp(challenge.challengeId, code), audience);
}
