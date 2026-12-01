import { router } from 'expo-router';
import { Notice, ScreenContainer, SignInPanel } from '@matrimony/ui';

export default function StaffSignInScreen() {
  return (
    <ScreenContainer overline="Data Entry Portal" title="Staff sign in" subtitle="For brokers, matchmakers, branch admins and platform admins.">
      <Notice tone="info" title="Development staff accounts" message="Lakshmi P. (Hyderabad) 9000000001 · Kiran V. (Karimnagar) 9000000002 · Anitha R. (Bengaluru) 9000000003 · Platform admin 9000000000" />
      <SignInPanel audience="staff" onSignedIn={() => router.replace('/')} onForgotPassword={() => router.push('/forgot-password')} />
    </ScreenContainer>
  );
}
