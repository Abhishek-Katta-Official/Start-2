import { colors } from '@matrimony/config';
import { BrickStatisticsCard, HeroBanner, InfoCard, ResponsiveGrid, ScreenContainer } from '@matrimony/ui';
import { apiBaseUrl } from '../constants/apiBaseUrl';

export default function DiscoverScreen() {
  return (
    <ScreenContainer overline="Public Portal" title="Discover" subtitle="Find a life partner through self-service matrimony or a local marriage bureau.">
      <HeroBanner
        overline="Trusted by families"
        title="Find a partner who shares your values"
        body="Verified profiles, privacy you control, and expert matchmakers when you want them."
        primaryLabel="Start matching"
        secondaryLabel="Visit a bureau"
      />
      <ResponsiveGrid>
        <InfoCard title="Digital Matrimony" description="Choose a plan, search and filter profiles, and view your matches yourself." accentColor={colors.accentEmerald} />
        <InfoCard title="Local Marriage Bureau" description="Choose a branch and a matchmaker who verifies profiles and searches for you." accentColor={colors.accentAmber} />
        <BrickStatisticsCard
          title="Verified Profiles"
          description="Members verified by phone, photo and ID."
          baseUrl={apiBaseUrl}
          route="verification"
          accentColor={colors.success}
        />
      </ResponsiveGrid>
    </ScreenContainer>
  );
}
