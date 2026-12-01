import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { ScreenContainer } from '@matrimony/ui';
import { ProfileStatusPanel } from '../components/profile/ProfileStatusPanel';
import { StartProfileCard } from '../components/profile/StartProfileCard';
import { RequireSession } from '../components/RequireSession';
import { useMyMember } from '../hooks/useMyMember';
import { useMyProfile } from '../hooks/useMyProfile';

function ProfileOverview() {
  const member = useMyMember();
  const profile = useMyProfile();
  return member.isPending || profile.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : member.data ? (
    <ProfileStatusPanel member={member.data} profile={profile.data ?? null} />
  ) : (
    <StartProfileCard />
  );
}

export default function ProfileScreen() {
  return (
    <ScreenContainer overline="Phase 1 · Onboarding" title="My Profile" subtitle="Your biodata, verification status and next step.">
      <RequireSession>
        <ProfileOverview />
      </RequireSession>
    </ScreenContainer>
  );
}
