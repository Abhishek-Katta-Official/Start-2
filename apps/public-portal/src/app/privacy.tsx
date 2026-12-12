import { ScreenContainer } from '@matrimony/ui';
import { RequireSession } from '../components/RequireSession';
import { PrivacyCentre } from '../components/privacy/PrivacyCentre';

export default function PrivacyScreen() {
  return (
    <ScreenContainer overline="Privacy & safety" title="Privacy centre" subtitle="Choose who can find you and what they see, manage the members you blocked and your consents.">
      <RequireSession>
        <PrivacyCentre />
      </RequireSession>
    </ScreenContainer>
  );
}
