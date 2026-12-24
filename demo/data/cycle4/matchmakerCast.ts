import { createCyclePerson } from '../cycle1/createCyclePerson';
import { chooseLakshmi } from '../qa/qaMatchmaker';

const city = 'Hyderabad';

export async function createMatchmakerCast() {
  const divya = await createCyclePerson({ firstName: 'Divya', lastName: 'Menon', gender: 'Female', city, occupation: 'Architect', employer: 'Banyan Studio', aboutMe: 'Designs homes, paints on weekends and is close to her parents.' });
  const karthik = await createCyclePerson({ firstName: 'Karthik', lastName: 'Varma', gender: 'Male', city, occupation: 'Product Manager', employer: 'Charminar Software', aboutMe: 'Cooks on Sundays, reads history and calls his grandparents every evening.' });
  const chosen = await chooseLakshmi(divya);
  if (chosen.status !== 200) throw new Error(`Lakshmi could not be chosen: ${chosen.status} ${JSON.stringify(chosen.body)}`);
  return { city, divya, karthik };
}
