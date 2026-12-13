import { sendInterest } from '../qa/qaInterests';
import { createCyclePerson } from './createCyclePerson';
import { setLastSeen } from './setLastSeen';

const city = 'Tirupati';

export async function createSearchOptionsCast() {
  const vivek = await createCyclePerson({ firstName: 'Vivek', lastName: 'Chowdary', gender: 'Male', city, occupation: 'Product Manager', employer: 'Amazon', aboutMe: 'Product manager, marathon runner and a big fan of old Telugu films.' });
  const ananya = await createCyclePerson({ firstName: 'Ananya', lastName: 'Rao', gender: 'Female', city, occupation: 'Dentist', employer: 'Smile Care', aboutMe: 'Dentist who loves baking and Sunday temple visits with family.' });
  const bhavya = await createCyclePerson({ firstName: 'Bhavya', lastName: 'Reddy', gender: 'Female', city, occupation: 'Journalist', employer: 'The Hindu', aboutMe: 'Writes about food and culture; prefers to keep her activity private.' });
  const charitha = await createCyclePerson({ firstName: 'Charitha', lastName: 'Naidu', gender: 'Female', city, occupation: 'Lecturer', employer: 'SV University', aboutMe: 'Teaches English literature and plays the flute.' });
  const sanjay = await createCyclePerson({ firstName: 'Sanjay', lastName: 'Kumar', gender: 'Male', city, occupation: 'Accountant', employer: 'Infosys', aboutMe: 'Accountant who enjoys chess and travel.' });
  await setLastSeen(ananya, 'Members');
  await setLastSeen(bhavya, 'Nobody');
  await setLastSeen(charitha, 'Members');
  await sendInterest(vivek, charitha, 'Namaste Charitha, I enjoyed reading your profile. Would you like to connect?');
  return { city, vivek, ananya, bhavya, charitha, sanjay };
}
