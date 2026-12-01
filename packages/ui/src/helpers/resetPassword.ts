import { identityApi } from '@matrimony/api-client';
import type { RecoveryForm } from '../types/forms/RecoveryForm';
import { ensurePasswordsMatch } from './ensurePasswordsMatch';

export async function resetPassword(challengeId: string, values: RecoveryForm) {
  ensurePasswordsMatch(values.newPassword, values.confirmPassword);
  return (await identityApi.resetPassword(challengeId, values.code, values.newPassword)).message;
}
