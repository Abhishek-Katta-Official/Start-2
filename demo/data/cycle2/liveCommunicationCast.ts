import { createCyclePerson } from '../cycle1/createCyclePerson';
import { subscribe } from '../qa/qaChat';
import { clearNotifications, listByType } from '../qa/qaNotifications';

const city = 'Vizianagaram';

async function waitForWelcome(person: Awaited<ReturnType<typeof createCyclePerson>>) {
  while ((await listByType(person, 'profile.published')).length === 0) await new Promise((resolve) => setTimeout(resolve, 500));
}

export async function createLiveCommunicationCast() {
  const nitya = await createCyclePerson({ firstName: 'Nitya', lastName: 'Rao', gender: 'Female', city, occupation: 'Product Designer', employer: 'Freshworks', aboutMe: 'Designs apps, paints on Sundays and never says no to filter coffee.' });
  const rohit = await createCyclePerson({ firstName: 'Rohit', lastName: 'Naidu', gender: 'Male', city, occupation: 'Civil Engineer', employer: 'L&T', aboutMe: 'Builds bridges, runs half marathons and cooks biryani.' });
  const manoj = await createCyclePerson({ firstName: 'Manoj', lastName: 'Kumar', gender: 'Male', city, occupation: 'Banker', employer: 'SBI', aboutMe: 'Enjoys old Telugu songs and long drives.' });
  await Promise.all([waitForWelcome(nitya), waitForWelcome(rohit)]);
  await clearNotifications(rohit);
  await subscribe(nitya);
  return { nitya, rohit, manoj };
}
