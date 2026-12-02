import { membersApi } from '@matrimony/api-client';
import type { WalkInForm } from '../types/forms/WalkInForm';

export async function ensureNoDuplicates(values: WalkInForm) {
  const check = await membersApi.checkDuplicates({ externalMemberReference: values.externalReference.trim() || null });
  if (check.hasPotentialDuplicates) throw new Error(`Possible duplicate: ${check.candidates.map((candidate) => candidate.reason).join(' ')} Review the existing member before registering.`);
}
