export interface PreferenceProfile {
  name: string;
  appliesTo: string;
  photoVisibility: string;
  contactVisibility: string;
  channels: string[];
  language: string;
  matchmakerMayAct: boolean;
  memberMayChange: boolean;
}
