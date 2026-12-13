import type { QaPerson } from '../qa/qaPeople';
import { okApi } from '../qa/rawApi';

export async function setLastSeen(person: QaPerson, lastSeenVisibility: 'Everyone' | 'Members' | 'Connections' | 'Nobody') {
  const current = await okApi('privacy-safety/preferences', { token: await person.token() });
  await okApi('privacy-safety/preferences', { method: 'PUT', token: await person.token(), body: { ...current, lastSeenVisibility, expectedVersion: current.version } });
}
