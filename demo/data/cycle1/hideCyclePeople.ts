import { okApi } from '../qa/rawApi';
import { signInByPhone } from '../signInByPhone';
import { cyclePeopleRegistry } from './cyclePeopleRegistry';

async function hide(phone: string) {
  const { accessToken } = await signInByPhone(phone);
  const current = await okApi('privacy-safety/preferences', { token: accessToken });
  if (current.profileDiscoverability === 'Hidden') return false;
  await okApi('privacy-safety/preferences', { method: 'PUT', token: accessToken, body: { ...current, profileDiscoverability: 'Hidden', expectedVersion: current.version } });
  return true;
}

export async function hideCyclePeople() {
  let hidden = 0;
  for (const phone of cyclePeopleRegistry.list()) if (await hide(phone).catch(() => false)) hidden += 1;
  return hidden;
}
