import { signInByPhone } from '../signInByPhone';
import { okApi } from './rawApi';
import { listQaMemberPhones } from './runSql';

async function hide(phone: string) {
  const { accessToken } = await signInByPhone(phone);
  const current = await okApi('privacy-safety/preferences', { token: accessToken });
  if (current.profileDiscoverability === 'Hidden') return false;
  await okApi('privacy-safety/preferences', { method: 'PUT', token: accessToken, body: { ...current, profileDiscoverability: 'Hidden', expectedVersion: current.version } });
  return true;
}

export async function hideQaMembers() {
  let hidden = 0;
  for (const phone of listQaMemberPhones()) if (await hide(phone)) hidden += 1;
  return hidden;
}
