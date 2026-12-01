import { router } from 'expo-router';
import { RegisterPanel, ScreenContainer } from '@matrimony/ui';

export default function RegisterScreen() {
  return (
    <ScreenContainer overline="Public Portal" title="Create your account" subtitle="Register with your email or mobile number and a password.">
      <RegisterPanel onRegistered={() => router.replace('/profile')} onSignIn={() => router.replace('/sign-in')} />
    </ScreenContainer>
  );
}
