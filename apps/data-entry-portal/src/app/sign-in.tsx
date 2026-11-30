import { router } from 'expo-router';
import { Notice, OtpSignInPanel, ScreenContainer } from '@matrimony/ui';

export default function StaffSignInScreen() {
  return (
    <ScreenContainer overline="Data Entry Portal" title="Staff sign in" subtitle="For matchmakers, branch admins and platform admins.">
      <Notice tone="info" title="Development staff accounts" message="Lakshmi P. (Hyderabad) 9000000001 · Kiran V. (Karimnagar) 9000000002 · Anitha R. (Bengaluru) 9000000003 · Platform admin 9000000000" />
      <OtpSignInPanel audience="staff" onSignedIn={() => router.replace('/verification')} />
    </ScreenContainer>
  );
}
