import { colors } from '@matrimony/config';
import { BrickStatisticsCard, ResponsiveGrid, ScreenContainer } from '@matrimony/ui';
import { apiBaseUrl } from '../constants/apiBaseUrl';

export default function MembersScreen() {
  return (
    <ScreenContainer title="Members" subtitle="Register members and manage their account status.">
      <ResponsiveGrid>
        <BrickStatisticsCard
          title="Members"
          description="Create, pause or archive member accounts."
          baseUrl={apiBaseUrl}
          route="members"
          accentColor={colors.blue}
        />
      </ResponsiveGrid>
    </ScreenContainer>
  );
}
