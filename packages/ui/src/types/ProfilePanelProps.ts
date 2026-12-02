import type { MyProfile } from '@matrimony/api-client';
import type { ProfileManagement } from './ProfileManagement';

export interface ProfilePanelProps {
  management: ProfileManagement;
  profile: MyProfile;
  canRestoreArchived?: boolean;
}
