import { demoSettings } from '../support/demoSettings';
import { demoBrokers, demoMembers } from './demoPeople';
import { seedBroker } from './seedBroker';
import { seedMember } from './seedMember';
import { signInByPhone } from './signInByPhone';

export async function seedDemoData(report: (line: string) => void) {
  const { accessToken } = await signInByPhone(demoSettings.platformAdminPhone);
  for (const broker of demoBrokers) report(await seedBroker(accessToken, broker));
  for (const member of demoMembers) report(await seedMember(accessToken, member));
}
