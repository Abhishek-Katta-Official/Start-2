import { okApi } from '../qa/rawApi';
import { uploadApprovedPhoto } from '../qa/qaPhotos';
import { createCyclePerson } from './createCyclePerson';

const city = 'Nellore';

export async function createPhotoRequestCast() {
  const meera = await createCyclePerson({ firstName: 'Meera', lastName: 'Iyer', gender: 'Female', city, occupation: 'Architect', employer: 'Studio Lotus', aboutMe: 'Designs homes, sketches temples on weekends and loves filter coffee.' });
  const divya = await createCyclePerson({ firstName: 'Divya', lastName: 'Nair', gender: 'Female', city, occupation: 'Doctor', employer: 'Narayana Hospital', aboutMe: 'Paediatrician, Bharatanatyam dancer and a keen gardener.' });
  const arjun = await createCyclePerson({ firstName: 'Arjun', lastName: 'Reddy', gender: 'Male', city, occupation: 'Software Engineer', employer: 'Zoho', aboutMe: 'Builds apps by day, plays the mridangam by night.' });
  const karthik = await createCyclePerson({ firstName: 'Karthik', lastName: 'Varma', gender: 'Male', city, occupation: 'Chartered Accountant', employer: 'KPMG', aboutMe: 'Numbers at work, cricket at home.' });
  await uploadApprovedPhoto(meera, 'OnRequest', [176, 92, 120]);
  await uploadApprovedPhoto(meera, 'OnRequest', [122, 60, 96]);
  await uploadApprovedPhoto(divya, 'OnRequest', [64, 112, 160]);
  await okApi(`profiles/${meera.profileId}/photo-requests`, { method: 'POST', token: await karthik.token(), body: {} });
  await okApi(`profiles/${divya.profileId}/photo-requests`, { method: 'POST', token: await arjun.token(), body: {} });
  return { city, meera, divya, arjun, karthik };
}
