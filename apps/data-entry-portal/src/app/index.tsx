import { colors } from '@matrimony/config';
import { BrickStatisticsCard, ResponsiveGrid, ScreenContainer } from '@matrimony/ui';
import { apiBaseUrl } from '../constants/apiBaseUrl';

export default function DashboardScreen() {
  return (
    <ScreenContainer title="Dashboard" subtitle="Bureau staff and matchmakers enter and verify member data here.">
      <ResponsiveGrid>
        <BrickStatisticsCard
          title="Members"
          description="Member accounts registered at this bureau."
          baseUrl={apiBaseUrl}
          route="members"
          accentColor={colors.blue}
        />
        <BrickStatisticsCard
          title="Profiles"
          description="Biodata entered for members."
          baseUrl={apiBaseUrl}
          route="profiles"
          accentColor={colors.teal}
        />
        <BrickStatisticsCard
          title="Pending Verification"
          description="Phone, photo and ID checks."
          baseUrl={apiBaseUrl}
          route="verification"
          accentColor={colors.green}
        />
        <BrickStatisticsCard
          title="CRM Leads"
          description="Leads and follow-ups."
          baseUrl={apiBaseUrl}
          route="crm"
          accentColor={colors.orange}
        />
      </ResponsiveGrid>
    </ScreenContainer>
  );
}
