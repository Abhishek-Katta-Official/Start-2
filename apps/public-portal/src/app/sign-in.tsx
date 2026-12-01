import { router } from 'expo-router';
import { ScreenContainer, SignInPanel } from '@matrimony/ui';

export default function SignInScreen() {
  return (
    <ScreenContainer overline="Public Portal" title="Welcome" subtitle="Sign in with a code sent to your mobile, or with your password.">
      <SignInPanel audience="member" onSignedIn={() => router.replace('/profile')} onForgotPassword={() => router.push('/forgot-password')} onRegister={() => router.push('/register')} />
    </ScreenContainer>
  );
}
