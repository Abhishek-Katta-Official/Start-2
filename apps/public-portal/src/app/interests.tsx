import { colors } from '@matrimony/config';
import { BrickStatisticsCard, ResponsiveGrid, ScreenContainer } from '@matrimony/ui';
import { apiBaseUrl } from '../constants/apiBaseUrl';

export default function InterestsScreen() {
  return (
    <ScreenContainer overline="Public Portal" title="Interests" subtitle="Interests you sent and received.">
      <ResponsiveGrid>
        <BrickStatisticsCard
          title="Interests"
          description="Accepted interests unlock chat."
          baseUrl={apiBaseUrl}
          route="interests"
          accentColor={colors.accentSapphire}
        />
      </ResponsiveGrid>
    </ScreenContainer>
  );
}
