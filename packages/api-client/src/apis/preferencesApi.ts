import type { PartnerPreference } from '../types/PartnerPreference';
import { createPreferenceWorkspaceApi } from './createPreferenceWorkspaceApi';

const mine = createPreferenceWorkspaceApi('preferences/me');

export const preferencesApi = {
  mine,
  forMember: (memberUserId: string) => createPreferenceWorkspaceApi(`preferences/members/${memberUserId}`),
  readMine: () => mine.read(),
  saveMine: (body: PartnerPreference) => mine.saveLegacy(body),
  activateMine: () => mine.activate(true),
};
