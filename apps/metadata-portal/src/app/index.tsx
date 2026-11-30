import { colors } from '@matrimony/config';
import { BrickStatisticsCard, ResponsiveGrid, ScreenContainer } from '@matrimony/ui';
import { apiBaseUrl } from '../constants/apiBaseUrl';

export default function OverviewScreen() {
  return (
    <ScreenContainer overline="Metadata Portal" title="Overview" subtitle="Control the Public Portal and the Data Entry Portal from one place.">
      <ResponsiveGrid>
        <BrickStatisticsCard
          title="Tenants"
          description="Marriage bureaus on the platform."
          baseUrl={apiBaseUrl}
          route="tenants"
          accentColor={colors.accentAmber}
        />
        <BrickStatisticsCard
          title="Branches"
          description="Local branches of each bureau."
          baseUrl={apiBaseUrl}
          route="branches"
          accentColor={colors.accentEmerald}
        />
        <BrickStatisticsCard
          title="Subscriptions"
          description="Active plans across both portals."
          baseUrl={apiBaseUrl}
          route="subscriptions"
          accentColor={colors.success}
        />
      </ResponsiveGrid>
    </ScreenContainer>
  );
}
