import { router } from 'expo-router';
import { OtpSignInPanel, ScreenContainer } from '@matrimony/ui';

export default function SignInScreen() {
  return (
    <ScreenContainer overline="Public Portal" title="Welcome" subtitle="Register or sign in with your mobile number.">
      <OtpSignInPanel audience="member" onSignedIn={() => router.replace('/profile')} />
    </ScreenContainer>
  );
}
