import type { AudienceVisibility } from './AudienceVisibility';
import type { ProfileDiscoverability } from './ProfileDiscoverability';

export interface PrivacyPreferences {
  profileDiscoverability: ProfileDiscoverability;
  photoVisibility: AudienceVisibility;
  contactVisibility: AudienceVisibility;
  onlineStatusVisibility: AudienceVisibility;
  lastSeenVisibility: AudienceVisibility;
  version: number;
  updatedAt: string;
}
