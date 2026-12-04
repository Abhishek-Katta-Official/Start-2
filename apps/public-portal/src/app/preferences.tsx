import { preferencesApi } from '@matrimony/api-client';
import { PreferenceManagementPanel, ScreenContainer } from '@matrimony/ui';
import { RequireSession } from '../components/RequireSession';

export default function PreferencesScreen() {
  return (
    <ScreenContainer overline="Partner preferences" title="What I am looking for" subtitle="Choose how important each criterion is. Changes stay in a draft until you activate them.">
      <RequireSession>
        <PreferenceManagementPanel api={preferencesApi.mine} cacheKey="me" />
      </RequireSession>
    </ScreenContainer>
  );
}
