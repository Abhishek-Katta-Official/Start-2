import { ActivityIndicator } from 'react-native';
import { router, type Href } from 'expo-router';
import { colors } from '@matrimony/config';
import { profilesApi } from '@matrimony/api-client';
import { ActionRow, ProfileManagementPanel, ScreenContainer } from '@matrimony/ui';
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
    <>
      <ProfileStatusPanel member={member.data} profile={profile.data ?? null} />
      {profile.data && <ProfileManagementPanel api={profilesApi.mine} cacheKey="me" />}
    </>
  ) : (
    <StartProfileCard />
  );
}

export default function ProfileScreen() {
  return (
    <ScreenContainer overline="Phase 1 · Onboarding" title="My Profile" subtitle="Your biodata, completion, photos, documents, versions and how others see you.">
      <RequireSession>
        <ActionRow actions={[{ label: 'Get details checked', onPress: () => router.push('/verification' as Href), variant: 'secondary' }, { label: 'Privacy', onPress: () => router.push('/privacy' as Href), variant: 'secondary' }, { label: 'Photo requests', onPress: () => router.push('/photo-requests' as Href), variant: 'secondary' }]} />
        <ProfileOverview />
      </RequireSession>
    </ScreenContainer>
  );
}
