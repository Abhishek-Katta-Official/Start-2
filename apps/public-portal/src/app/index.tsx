import { router } from 'expo-router';
import { usePortalUi, useSession } from '@matrimony/api-client';
import { colors } from '@matrimony/config';
import { BrickStatisticsCard, HeroBanner, InfoCard, ResponsiveGrid, ScreenContainer } from '@matrimony/ui';
import { apiBaseUrl } from '../constants/apiBaseUrl';

export default function DiscoverScreen() {
  const portalUi = usePortalUi('public');
  const session = useSession();

  return (
    <ScreenContainer overline="Public Portal" title="Discover" subtitle="Find a life partner through self-service matrimony or a local marriage bureau.">
      <HeroBanner
        overline="Trusted by families"
        title={portalUi?.banner || 'Find a partner who shares your values'}
        body="Verified profiles, privacy you control, and expert matchmakers when you want them."
        primaryLabel={session ? 'Continue my profile' : 'Start matching'}
        secondaryLabel="Visit a bureau"
        onPrimaryPress={() => router.navigate(session ? '/profile' : '/sign-in')}
        onSecondaryPress={() => router.navigate(session ? '/bureau' : '/sign-in')}
      />
      <ResponsiveGrid>
        <InfoCard title="Digital Matrimony" description="Choose a plan, search and filter profiles, and view your matches yourself." accentColor={colors.accentEmerald} />
        <InfoCard title="Local Marriage Bureau" description="Choose a branch and a matchmaker who verifies profiles and searches for you." accentColor={colors.accentAmber} />
        <BrickStatisticsCard title="Published Profiles" description="Verified by bureau staff and visible in search." baseUrl={apiBaseUrl} route="profiles" accentColor={colors.success} />
      </ResponsiveGrid>
    </ScreenContainer>
  );
}
