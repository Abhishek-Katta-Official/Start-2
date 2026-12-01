import { router } from 'expo-router';
import { AccountCenter, ScreenContainer } from '@matrimony/ui';
import { RequireStaff } from '../components/RequireStaff';

export default function AccountScreen() {
  return (
    <ScreenContainer overline="Account & security" title="My account" subtitle="Your sign-in details, contacts, password and signed-in devices.">
      <RequireStaff>
        <AccountCenter onSignedOut={() => router.replace('/sign-in')} />
      </RequireStaff>
    </ScreenContainer>
  );
}
