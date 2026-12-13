import { router } from 'expo-router';
import { AuthColumn, RegisterPanel, ScreenContainer } from '@matrimony/ui';

export default function RegisterScreen() {
  return (
    <ScreenContainer overline="Public Portal" title="Create your account" subtitle="Register with your email or mobile number and a password.">
      <AuthColumn>
        <RegisterPanel onRegistered={() => router.replace('/profile')} onSignIn={() => router.replace('/sign-in')} />
      </AuthColumn>
    </ScreenContainer>
  );
}
