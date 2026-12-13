import type { DemoMember } from '../DemoMember';
import { seedMember } from '../seedMember';
import { signInByPhone } from '../signInByPhone';
import { demoSettings } from '../../support/demoSettings';
import { okApi } from './rawApi';
import { qaRun } from './qaRun';

export interface QaPerson {
  phone: string;
  firstName: string;
  displayName: string;
  gender: 'Female' | 'Male';
  userId: string;
  profileId: string;
  profileNumber: string;
  token: () => Promise<string>;
}

const tokenLifetimeMs = 10 * 60_000;

function cachedToken(phone: string) {
  let cached: { value: string; at: number } | null = null;
  return async () => {
    if (!cached || Date.now() - cached.at > tokenLifetimeMs) cached = { value: (await signInByPhone(phone)).accessToken, at: Date.now() };
    return cached.value;
  };
}

export const adminToken = cachedToken(demoSettings.platformAdminPhone);
export const staffToken = (phone: string) => cachedToken(phone);

function describeMember(firstName: string, gender: 'Female' | 'Male', phone: string, city: string): DemoMember {
  const isFemale = gender === 'Female';
  return {
    phone, firstName, lastName: qaRun.surname, gender,
    dateOfBirth: isFemale ? '1997-03-14' : '1994-08-21', heightCm: isFemale ? 160 : 177,
    city, state: 'Telangana', motherTongue: 'Telugu', education: 'B.Tech', occupation: 'Engineer', employer: 'QA Labs',
    income: '10-15 LPA', diet: 'Vegetarian', birthStar: 'Rohini', rashi: 'Vrishabha', aboutMe: `QA test member for run ${qaRun.id}.`,
  };
}

export async function createQaPerson(tag: string, gender: 'Female' | 'Male', city = 'Warangal'): Promise<QaPerson> {
  const phone = qaRun.nextPhone();
  const firstName = `${tag}${qaRun.suffix}`;
  await seedMember(await adminToken(), describeMember(firstName, gender, phone, city));
  const token = cachedToken(phone);
  const session = await signInByPhone(phone);
  const profile = await okApi<{ id: string; profileNumber: string }>('profiles/me', { token: session.accessToken });
  return { phone, firstName, displayName: `${firstName} ${qaRun.surname}`, gender, userId: session.user.userId, profileId: profile.id, profileNumber: profile.profileNumber, token };
}

export async function createQaPeople(count: number, firstNames: string[], gender: 'Female' | 'Male') {
  const people: QaPerson[] = [];
  for (let index = 0; index < count; index += 1) people.push(await createQaPerson(firstNames[index % firstNames.length], gender));
  return people;
}
