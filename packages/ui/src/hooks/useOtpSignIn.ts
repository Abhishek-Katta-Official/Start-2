import { useState } from 'react';
import { identityApi, type OtpChallenge, type Session } from '@matrimony/api-client';
import { completeOtpSignIn } from '../helpers/completeOtpSignIn';
import type { OtpSignIn } from '../types/OtpSignIn';
import { useAsyncAction } from './useAsyncAction';

export function useOtpSignIn(audience: 'member' | 'staff', onSignedIn: (session: Session) => void): OtpSignIn {
  const [phoneNumber, changePhoneNumber] = useState('');
  const [code, changeCode] = useState('');
  const [challenge, setChallenge] = useState<OtpChallenge | null>(null);
  const action = useAsyncAction();
  return {
    ...action,
    phoneNumber,
    code,
    challenge,
    changePhoneNumber,
    changeCode,
    requestCode: () => action.run(async () => setChallenge(await identityApi.requestOtp(phoneNumber))),
    verifyCode: () => action.run(async () => onSignedIn(await completeOtpSignIn(challenge!, code, audience))),
    restart: () => setChallenge(null),
  };
}
