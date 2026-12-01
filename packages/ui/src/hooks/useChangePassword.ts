import { useState } from 'react';
import { identityApi } from '@matrimony/api-client';
import { ensurePasswordsMatch } from '../helpers/ensurePasswordsMatch';
import { useAsyncAction } from './useAsyncAction';
import { useFormState } from './useFormState';

const changePassword = async (values: { current: string; next: string; confirm: string }) => {
  ensurePasswordsMatch(values.next, values.confirm);
  return (await identityApi.changePassword(values.current || null, values.next)).message;
};

export function useChangePassword() {
  const form = useFormState({ current: '', next: '', confirm: '' });
  const [message, setMessage] = useState<string | null>(null);
  const action = useAsyncAction();
  return { form, message, action, save: () => action.run(() => changePassword(form.values).then(setMessage)) };
}
