import { router } from 'expo-router';
import { AccountCenter, AppearanceSetting, ScreenContainer } from '@matrimony/ui';
import { RequireSession } from '../components/RequireSession';

export default function AccountScreen() {
  return (
    <ScreenContainer overline="Account & security" title="My account" subtitle="Your sign-in details, contacts, password, signed-in devices and appearance.">
      <AppearanceSetting />
      <RequireSession>
        <AccountCenter onSignedOut={() => router.replace('/')} />
      </RequireSession>
    </ScreenContainer>
  );
}
