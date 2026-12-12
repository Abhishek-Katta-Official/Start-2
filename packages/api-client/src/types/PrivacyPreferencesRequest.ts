import type { AudienceVisibility } from './AudienceVisibility';
import type { ProfileDiscoverability } from './ProfileDiscoverability';

export interface PrivacyPreferencesRequest {
  profileDiscoverability: ProfileDiscoverability;
  photoVisibility: AudienceVisibility;
  contactVisibility: AudienceVisibility;
  onlineStatusVisibility: AudienceVisibility;
  lastSeenVisibility: AudienceVisibility;
  expectedVersion: number | null;
}
