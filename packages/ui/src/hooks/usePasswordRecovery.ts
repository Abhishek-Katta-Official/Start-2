import { useState } from 'react';
import { identityApi, type AcceptedResponse } from '@matrimony/api-client';
import { resetPassword } from '../helpers/resetPassword';
import type { RecoveryForm } from '../types/forms/RecoveryForm';
import { useAsyncAction } from './useAsyncAction';
import { useFormState } from './useFormState';

export function usePasswordRecovery() {
  const form = useFormState<RecoveryForm>({ identifier: '', code: '', newPassword: '', confirmPassword: '' });
  const [request, setRequest] = useState<AcceptedResponse | null>(null);
  const [done, setDone] = useState<string | null>(null);
  const action = useAsyncAction();
  const { values } = form;
  return {
    form, request, done, action,
    requestCode: () => action.run(async () => setRequest(await identityApi.forgotPassword(values.identifier))),
    reset: () => action.run(() => resetPassword(request!.challenge!.challengeId, values).then(setDone)),
  };
}
