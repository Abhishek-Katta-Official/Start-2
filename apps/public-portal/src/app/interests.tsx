import { colors } from '@matrimony/config';
import { BrickStatisticsCard, ResponsiveGrid, ScreenContainer } from '@matrimony/ui';
import { apiBaseUrl } from '../constants/apiBaseUrl';

export default function InterestsScreen() {
  return (
    <ScreenContainer title="Interests" subtitle="Interests you sent and received.">
      <ResponsiveGrid>
        <BrickStatisticsCard
          title="Interests"
          description="Accepted interests unlock chat."
          baseUrl={apiBaseUrl}
          route="interests"
          accentColor={colors.blue}
        />
      </ResponsiveGrid>
    </ScreenContainer>
  );
}
