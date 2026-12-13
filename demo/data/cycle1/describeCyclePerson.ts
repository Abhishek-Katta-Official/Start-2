import type { DemoMember } from '../DemoMember';
import type { CyclePersonSpec } from './CyclePersonSpec';

export function describeCyclePerson(spec: CyclePersonSpec, phone: string): DemoMember {
  const isFemale = spec.gender === 'Female';
  return {
    phone,
    firstName: spec.firstName,
    lastName: spec.lastName,
    gender: spec.gender,
    dateOfBirth: isFemale ? '1997-03-14' : '1994-08-21',
    heightCm: isFemale ? 160 : 177,
    city: spec.city,
    state: 'Andhra Pradesh',
    motherTongue: 'Telugu',
    education: isFemale ? 'MBA' : 'B.Tech',
    occupation: spec.occupation,
    employer: spec.employer,
    income: '10-15 LPA',
    diet: 'Vegetarian',
    birthStar: 'Rohini',
    rashi: 'Vrishabha',
    aboutMe: spec.aboutMe,
  };
}
