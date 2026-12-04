import { ScreenContainer } from '@matrimony/ui';
import { RequirePlatformAdmin } from '../components/RequirePlatformAdmin';
import { PreferenceFieldSettingsPanel } from '../components/preference-fields/PreferenceFieldSettingsPanel';

export default function PreferenceFieldsScreen() {
  return (
    <ScreenContainer overline="Partner preferences" title="Preference fields" subtitle="Labels, availability, match modes and limits for every partner criterion, per platform, bureau and branch.">
      <RequirePlatformAdmin>
        <PreferenceFieldSettingsPanel />
      </RequirePlatformAdmin>
    </ScreenContainer>
  );
}
