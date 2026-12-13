import type { QaPerson } from '../qa/qaPeople';
import { sendInterest } from '../qa/qaInterests';
import { backdateReceivedInterests } from '../qa/runSql';
import { createCyclePerson } from './createCyclePerson';

const city = 'Guntur';

const suitors = [
  ['Vikram', 'Rao', 'Software Architect', 'TCS'],
  ['Naveen', 'Kumar', 'Lecturer', 'Andhra University'],
  ['Rahul', 'Joshi', 'Pharmacist', 'Apollo Pharmacy'],
  ['Sandeep', 'Goud', 'Civil Engineer', 'NCC'],
  ['Pavan', 'Teja', 'Designer', 'Freelance'],
  ['Harsha', 'Vardhan', 'Bank Officer', 'HDFC Bank'],
  ['Kiran', 'Babu', 'Lawyer', 'High Court'],
  ['Manoj', 'Shetty', 'Chef', 'Taj Hotels'],
  ['Ajay', 'Varma', 'Data Analyst', 'Deloitte'],
  ['Srinivas', 'Murthy', 'Agronomist', 'ITC'],
] as const;

async function createSuitor([firstName, lastName, occupation, employer]: (typeof suitors)[number]) {
  return createCyclePerson({ firstName, lastName, gender: 'Male', city, occupation, employer, aboutMe: `${occupation} who loves family get-togethers and weekend cricket.` });
}

export async function createInterestRepliesCast() {
  const sneha = await createCyclePerson({ firstName: 'Sneha', lastName: 'Patil', gender: 'Female', city, occupation: 'Product Designer', employer: 'Swiggy', aboutMe: 'Designs apps, paints with watercolours and loves monsoon treks.' });
  const tarun = await createCyclePerson({ firstName: 'Tarun', lastName: 'Mehta', gender: 'Male', city, occupation: 'Doctor', employer: 'AIIMS Mangalagiri', aboutMe: 'Cardiologist, veena player and an early riser.' });
  const senders: QaPerson[] = [];
  for (const suitor of suitors) senders.push(await createSuitor(suitor));
  for (const sender of senders) await sendInterest(sender, sneha, `Namaste Sneha, I am ${sender.firstName}. Our families share similar values; I would be glad to connect.`);
  backdateReceivedInterests(sneha.userId, 4);
  return { city, sneha, tarun, senders };
}
