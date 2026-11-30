import { colors } from '@matrimony/config';
import { BrickStatisticsCard, ResponsiveGrid, ScreenContainer } from '@matrimony/ui';
import { apiBaseUrl } from '../constants/apiBaseUrl';

export default function TenantsScreen() {
  return (
    <ScreenContainer overline="Metadata Portal" title="Tenants and Branches" subtitle="Approve bureaus and manage their branches.">
      <ResponsiveGrid>
        <BrickStatisticsCard
          title="Tenants"
          description="Bureau onboarding and settings."
          baseUrl={apiBaseUrl}
          route="tenants"
          accentColor={colors.accentAmber}
        />
        <BrickStatisticsCard
          title="Branches"
          description="Branches members choose in the assisted path."
          baseUrl={apiBaseUrl}
          route="branches"
          accentColor={colors.accentEmerald}
        />
        <BrickStatisticsCard
          title="Audit Log"
          description="Administrative changes across the platform."
          baseUrl={apiBaseUrl}
          route="admin"
          accentColor={colors.accentRuby}
        />
      </ResponsiveGrid>
    </ScreenContainer>
  );
}
