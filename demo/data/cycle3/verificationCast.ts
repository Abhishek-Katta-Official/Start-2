import type { Browser } from '@playwright/test';
import { createCyclePerson } from '../cycle1/createCyclePerson';
import { drawCertificate } from './drawCertificate';

const city = 'Warangal';

export async function createVerificationCast(browser: Browser) {
  const ananya = await createCyclePerson({ firstName: 'Ananya', lastName: 'Rao', gender: 'Female', city, occupation: 'Data Analyst', employer: 'Deccan Analytics', aboutMe: 'Reads mystery novels, runs on weekends and cooks for the whole family.' });
  const bhavana = await createCyclePerson({ firstName: 'Bhavana', lastName: 'Shetty', gender: 'Female', city, occupation: 'Teacher', employer: 'Green Valley School', aboutMe: 'Teaches science, sings Carnatic music and loves long train journeys.' });
  const rohan = await createCyclePerson({ firstName: 'Rohan', lastName: 'Desai', gender: 'Male', city, occupation: 'Civil Engineer', employer: 'Kakatiya Builders', aboutMe: 'Builds bridges by day, plays badminton in the evening.' });
  return { city, ananya, bhavana, rohan, certificate: await drawCertificate(browser, ananya.displayName, 'Master of Business Administration') };
}
