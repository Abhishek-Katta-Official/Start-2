import { router } from 'expo-router';
import { AuthColumn, ForgotPasswordPanel, ScreenContainer } from '@matrimony/ui';

export default function ForgotPasswordScreen() {
  return (
    <ScreenContainer overline="Account recovery" title="Reset your password" subtitle="We'll send a one-time code to the email or mobile number on your account.">
      <AuthColumn>
        <ForgotPasswordPanel onSignIn={() => router.replace('/sign-in')} />
      </AuthColumn>
    </ScreenContainer>
  );
}
