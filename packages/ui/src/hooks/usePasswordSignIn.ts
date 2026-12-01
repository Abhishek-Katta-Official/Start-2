import { identityApi, type Session } from '@matrimony/api-client';
import { acceptSession } from '../helpers/acceptSession';
import { useAsyncAction } from './useAsyncAction';
import { useFormState } from './useFormState';

export function usePasswordSignIn(audience: 'member' | 'staff', onSignedIn: (session: Session) => void) {
  const form = useFormState({ identifier: '', password: '' });
  const action = useAsyncAction();
  const signIn = () => action.run(async () => onSignedIn(acceptSession(await identityApi.login(form.values.identifier, form.values.password), audience)));
  return { form, action, signIn };
}
