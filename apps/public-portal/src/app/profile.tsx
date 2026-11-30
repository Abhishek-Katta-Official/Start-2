import { colors } from '@matrimony/config';
import { BrickStatisticsCard, ResponsiveGrid, ScreenContainer } from '@matrimony/ui';
import { apiBaseUrl } from '../constants/apiBaseUrl';

export default function ProfileScreen() {
  return (
    <ScreenContainer overline="Public Portal" title="My Profile" subtitle="Your biodata, partner preferences and plan.">
      <ResponsiveGrid>
        <BrickStatisticsCard
          title="Profile"
          description="Personal, family, education, career and horoscope details."
          baseUrl={apiBaseUrl}
          route="profiles"
          accentColor={colors.accentSapphire}
        />
        <BrickStatisticsCard
          title="Partner Preferences"
          description="Age, height, religion, location, education and income."
          baseUrl={apiBaseUrl}
          route="preferences"
          accentColor={colors.accentPlum}
        />
        <BrickStatisticsCard
          title="Subscription"
          description="Your plan, from Free to Luxury."
          baseUrl={apiBaseUrl}
          route="subscriptions"
          accentColor={colors.success}
        />
      </ResponsiveGrid>
    </ScreenContainer>
  );
}
