import { identityApi, sessionStore, type OtpChallenge, type Session } from '@matrimony/api-client';

export async function completeOtpSignIn(challenge: OtpChallenge, code: string, audience: 'member' | 'staff'): Promise<Session> {
  const session = await identityApi.verifyOtp(challenge.challengeId, code);
  if (audience === 'staff' && !session.user.isStaff) throw new Error('This portal is for bureau staff. Members should use the Public Portal.');
  sessionStore.save(session);
  return session;
}
