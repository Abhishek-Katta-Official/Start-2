import { router } from 'expo-router';
import { Notice, OtpSignInPanel, ScreenContainer } from '@matrimony/ui';

export default function AdminSignInScreen() {
  return (
    <ScreenContainer overline="Metadata Portal" title="Admin sign in" subtitle="Platform admins control matching, plans and portal settings.">
      <Notice tone="info" title="Development platform admin" message="9000000000" />
      <OtpSignInPanel audience="staff" onSignedIn={() => router.replace('/matching')} />
    </ScreenContainer>
  );
}
