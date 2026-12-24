import { createCyclePerson } from '../cycle1/createCyclePerson';
import { sriLakshmiTenantId } from '../demoPeople';
import { askToMove, changeBranch } from '../qa/qaBranches';
import { chooseLakshmi, lakshmi } from '../qa/qaMatchmaker';
import { adminToken } from '../qa/qaPeople';
import { okApi } from '../qa/rawApi';
import { seedBroker } from '../seedBroker';

export const branchName = 'Warangal - Hanamkonda';
const phoneTail = String(Date.now()).slice(-7);

export const vimala = { phone: `91${phoneTail}1`, name: 'Vimala K.' };
export const harini = { phone: `91${phoneTail}2`, name: 'Harini S.' };
export const branchCode = `WGL${phoneTail.slice(-3)}`;

const listDesk = async () => okApi<{ id: string; code: string; status: string }[]>('branches/desk', { token: await adminToken() });

export async function readNewBranchId() {
  return (await listDesk()).find((branch) => branch.code === branchCode)!.id;
}

export async function createBranchCast() {
  const sahithi = await createCyclePerson({ firstName: 'Sahithi', lastName: 'Rao', gender: 'Female', city: 'Hyderabad', occupation: 'Pharmacist', employer: 'Green Leaf Pharmacy', aboutMe: 'Reads Telugu poetry and walks at sunrise.' });
  const karthik = await createCyclePerson({ firstName: 'Karthik', lastName: 'Varma', gender: 'Male', city: 'Warangal', occupation: 'Teacher', employer: 'Kakatiya School', aboutMe: 'Teaches physics and grows vegetables on the terrace.' });
  for (const member of [sahithi, karthik]) if ((await chooseLakshmi(member)).status !== 200) throw new Error('Lakshmi could not be chosen.');
  const membershipId = (await okApi('members/me', { token: await sahithi.token() })).id as string;
  return { sahithi, karthik, membershipId };
}

async function employ(person: typeof vimala, roleCode: string, branchId: string) {
  await seedBroker(await adminToken(), { phoneNumber: person.phone, displayName: person.name, roleCode, tenantId: sriLakshmiTenantId, branchId } as unknown as Parameters<typeof seedBroker>[1]);
}

export async function staffTheNewBranch(cast: Awaited<ReturnType<typeof createBranchCast>>) {
  const branchId = await readNewBranchId();
  await employ(vimala, 'BRANCH_ADMIN', branchId);
  await employ(harini, 'MATCHMAKER', branchId);
  const asked = await askToMove(cast.karthik, branchId, await lakshmi.token(), 'He teaches in Warangal and his parents live there');
  if (asked.status !== 200) throw new Error(`The move was not asked: ${JSON.stringify(asked.body)}`);
}

export async function pauseTheNewBranch() {
  const branch = (await listDesk()).find((item) => item.code === branchCode);
  if (branch?.status === 'Active') await changeBranch(branch.id, 'suspend', 'The demo is finished');
}
