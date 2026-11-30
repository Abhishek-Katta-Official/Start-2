import { colors } from '@matrimony/config';
import { BrickStatisticsCard, ResponsiveGrid, ScreenContainer } from '@matrimony/ui';
import { apiBaseUrl } from '../constants/apiBaseUrl';

export default function VerificationScreen() {
  return (
    <ScreenContainer overline="Data Entry Portal" title="Verification" subtitle="Verify phone numbers, photos and government IDs.">
      <ResponsiveGrid>
        <BrickStatisticsCard
          title="Verification Requests"
          description="Requests waiting for a matchmaker."
          baseUrl={apiBaseUrl}
          route="verification"
          accentColor={colors.success}
        />
      </ResponsiveGrid>
    </ScreenContainer>
  );
}
