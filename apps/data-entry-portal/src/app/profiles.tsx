import { colors } from '@matrimony/config';
import { BrickStatisticsCard, ResponsiveGrid, ScreenContainer } from '@matrimony/ui';
import { apiBaseUrl } from '../constants/apiBaseUrl';

export default function ProfilesScreen() {
  return (
    <ScreenContainer overline="Data Entry Portal" title="Profiles" subtitle="Enter biodata and partner preferences on behalf of members.">
      <ResponsiveGrid>
        <BrickStatisticsCard
          title="Profiles"
          description="Personal, family, education, career and horoscope details."
          baseUrl={apiBaseUrl}
          route="profiles"
          accentColor={colors.accentEmerald}
        />
        <BrickStatisticsCard
          title="Partner Preferences"
          description="Preferences that feed the match engine."
          baseUrl={apiBaseUrl}
          route="preferences"
          accentColor={colors.accentPlum}
        />
      </ResponsiveGrid>
    </ScreenContainer>
  );
}
