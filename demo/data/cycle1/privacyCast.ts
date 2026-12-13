import { okApi } from '../qa/rawApi';
import { createCyclePerson } from './createCyclePerson';

const city = 'Kakinada';

export async function createPrivacyCast() {
  const priya = await createCyclePerson({ firstName: 'Priya', lastName: 'Sharma', gender: 'Female', city, occupation: 'Teacher', employer: 'Kendriya Vidyalaya', aboutMe: 'Teaches maths, sings Carnatic music and loves long train journeys.' });
  const mohan = await createCyclePerson({ firstName: 'Mohan', lastName: 'Rao', gender: 'Male', city, occupation: 'Civil Engineer', employer: 'L&T', aboutMe: 'Builds bridges and enjoys weekend cycling.' });
  const suman = await createCyclePerson({ firstName: 'Suman', lastName: 'Gupta', gender: 'Male', city, occupation: 'Banker', employer: 'SBI', aboutMe: 'Banker who cooks a mean biryani.' });
  for (const blocked of [mohan, suman]) await okApi('privacy-safety/blocks', { method: 'POST', token: await priya.token(), body: { blockedUserId: blocked.userId, reasonCode: null, reason: null } });
  await okApi('privacy-safety/consents', { method: 'POST', token: await priya.token(), body: { purposeCode: 'PROFILE_VISIBILITY', isGranted: true, channel: 'Web', evidenceReference: null } });
  return { priya, mohan, suman };
}
