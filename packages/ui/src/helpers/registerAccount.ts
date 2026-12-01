import { identityApi } from '@matrimony/api-client';
import type { RegistrationForm } from '../types/forms/RegistrationForm';
import { ensurePasswordsMatch } from './ensurePasswordsMatch';

export function registerAccount(values: RegistrationForm) {
  ensurePasswordsMatch(values.password, values.confirmPassword);
  return identityApi.register(values.displayName, values.identifier, values.password, values.acceptTerms === 'Yes');
}
