import { router } from 'expo-router';
import { AccountCenter, ScreenContainer } from '@matrimony/ui';
import { RequirePlatformAdmin } from '../components/RequirePlatformAdmin';

export default function AccountScreen() {
  return (
    <ScreenContainer overline="Account & security" title="My account" subtitle="Your sign-in details, contacts, password and signed-in devices.">
      <RequirePlatformAdmin>
        <AccountCenter onSignedOut={() => router.replace('/sign-in')} />
      </RequirePlatformAdmin>
    </ScreenContainer>
  );
}
