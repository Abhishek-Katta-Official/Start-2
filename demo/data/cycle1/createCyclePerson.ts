import { adminToken, staffToken, type QaPerson } from '../qa/qaPeople';
import { okApi } from '../qa/rawApi';
import { seedMember } from '../seedMember';
import { cycle1Run } from './cycle1Run';
import type { CyclePersonSpec } from './CyclePersonSpec';
import { cyclePeopleRegistry } from './cyclePeopleRegistry';
import { describeCyclePerson } from './describeCyclePerson';

export async function createCyclePerson(spec: CyclePersonSpec): Promise<QaPerson> {
  const phone = cycle1Run.nextPhone();
  await seedMember(await adminToken(), describeCyclePerson(spec, phone));
  cyclePeopleRegistry.add(phone);
  const token = staffToken(phone);
  const profile = await okApi<{ id: string; profileNumber: string; ownerUserId: string }>('profiles/me', { token: await token() });
  return { phone, firstName: spec.firstName, displayName: `${spec.firstName} ${spec.lastName}`, gender: spec.gender, userId: profile.ownerUserId, profileId: profile.id, profileNumber: profile.profileNumber, token };
}
