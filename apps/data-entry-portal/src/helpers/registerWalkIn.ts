import { membersApi, staffMembersApi, type RegisteredUser } from '@matrimony/api-client';
import { mapWalkInBasic, mapWalkInMembership } from '../mappers/walkInMapper';
import type { WalkInForm } from '../types/forms/WalkInForm';
import { ensureNoDuplicates } from './ensureNoDuplicates';
import { ensureWalkInReady } from './ensureWalkInReady';

const setUpMember = async (userId: string, values: WalkInForm) => {
  await membersApi.register(mapWalkInMembership(userId, values));
  await Promise.all([staffMembersApi.assignBureau(userId, values.branchId, values.matchmakerId), staffMembersApi.saveProfileSection(userId, 'basic', mapWalkInBasic(values))]);
};

export async function registerWalkIn(values: WalkInForm): Promise<RegisteredUser> {
  ensureWalkInReady(values);
  await ensureNoDuplicates(values);
  const registered = await staffMembersApi.registerUser(values.phoneNumber);
  if (!registered.isExisting) await setUpMember(registered.user.id, values);
  return registered;
}
