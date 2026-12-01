import { useState } from 'react';
import { identityApi, type Session, type VerificationChallenge } from '@matrimony/api-client';
import { acceptSession } from '../helpers/acceptSession';
import { registerAccount } from '../helpers/registerAccount';
import type { RegistrationForm } from '../types/forms/RegistrationForm';
import { useAsyncAction } from './useAsyncAction';
import { useFormState } from './useFormState';

const emptyRegistration: RegistrationForm = { displayName: '', identifier: '', password: '', confirmPassword: '', acceptTerms: '' };

export function useRegistration(onRegistered: (session: Session) => void) {
  const form = useFormState(emptyRegistration);
  const [challenge, setChallenge] = useState<VerificationChallenge | null>(null);
  const [code, setCode] = useState('');
  const action = useAsyncAction();
  const { values } = form;
  return {
    form, challenge, code, setCode, action,
    register: () => action.run(() => registerAccount(values).then(setChallenge)),
    verify: () => action.run(async () => onRegistered(acceptSession(await identityApi.verifyRegistration(challenge!.challengeId, code), 'member'))),
    resend: () => action.run(async () => setChallenge(await identityApi.resendRegistration(challenge!.challengeId))),
  };
}
