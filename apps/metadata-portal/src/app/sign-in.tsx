import { router } from 'expo-router';
import { Notice, ScreenContainer, SignInPanel } from '@matrimony/ui';

export default function AdminSignInScreen() {
  return (
    <ScreenContainer overline="Metadata Portal" title="Admin sign in" subtitle="Platform admins control the application UI, users, roles, permissions and the back office.">
      <Notice tone="info" title="Development platform admin" message="9000000000" />
      <SignInPanel audience="staff" onSignedIn={() => router.replace('/')} onForgotPassword={() => router.push('/forgot-password')} />
    </ScreenContainer>
  );
}
