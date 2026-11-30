import { colors } from '@matrimony/config';
import { BrickStatisticsCard, InfoCard, ResponsiveGrid, ScreenContainer } from '@matrimony/ui';
import { apiBaseUrl } from '../constants/apiBaseUrl';

export default function DiscoverScreen() {
  return (
    <ScreenContainer title="Discover" subtitle="Find a life partner through self-service matrimony or a local marriage bureau.">
      <ResponsiveGrid>
        <InfoCard title="Digital Matrimony" description="Choose a plan, search and filter profiles, and view your matches yourself." accentColor={colors.teal} />
        <InfoCard title="Local Marriage Bureau" description="Choose a branch and a matchmaker who verifies profiles and searches for you." accentColor={colors.orange} />
        <BrickStatisticsCard
          title="Verified Profiles"
          description="Members verified by phone, photo and ID."
          baseUrl={apiBaseUrl}
          route="verification"
          accentColor={colors.green}
        />
      </ResponsiveGrid>
    </ScreenContainer>
  );
}
