import { ScreenContainer } from '@matrimony/ui';
import { RequirePlatformAdmin } from '../components/RequirePlatformAdmin';
import { ProfileFieldSettingsPanel } from '../components/profile-settings/ProfileFieldSettingsPanel';

export default function ProfileSettingsScreen() {
  return (
    <ScreenContainer overline="Profile management" title="Profile fields" subtitle="Labels, visibility, requirements, public display and validation limits for every profile field, per platform, bureau and branch.">
      <RequirePlatformAdmin>
        <ProfileFieldSettingsPanel />
      </RequirePlatformAdmin>
    </ScreenContainer>
  );
}
