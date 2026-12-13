import { router, useLocalSearchParams } from 'expo-router';
import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { Notice, PremiumButton, ScreenContainer } from '@matrimony/ui';
import { ProfileViewContent } from '../../components/profile-view/ProfileViewContent';
import { RequireSession } from '../../components/RequireSession';
import { useProfileView } from '../../hooks/useProfileView';
import type { ProfileViewBodyProps } from '../../types/ProfileViewBodyProps';

function ProfileViewBody({ profileId }: ProfileViewBodyProps) {
  const view = useProfileView(profileId);
  return view.isPending ? (
    <ActivityIndicator color={colors.primary} />
  ) : view.data ? (
    <ProfileViewContent view={view.data} />
  ) : (
    <Notice tone="info" title="This profile is not available" message="It may be hidden, archived or not yet published." />
  );
}

export default function ProfileViewScreen() {
  const { profileId } = useLocalSearchParams<{ profileId: string }>();
  return (
    <ScreenContainer
      overline="Member profile"
      title="A life story, shared with care"
      subtitle="Only the details this member chose to share are shown."
      actions={<PremiumButton label="‹ Back" variant="ghost" onPress={() => (router.canGoBack() ? router.back() : router.navigate('/search'))} />}
    >
      <RequireSession>
        <ProfileViewBody profileId={profileId} />
      </RequireSession>
    </ScreenContainer>
  );
}
