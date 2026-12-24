import { colors } from '@matrimony/config';
import { BrickStatisticsCard, ResponsiveGrid, ScreenContainer } from '@matrimony/ui';
import { RequireStaff } from '../components/RequireStaff';
import { apiBaseUrl } from '../constants/apiBaseUrl';

function LeadsOverview() {
  return (
    <ScreenContainer overline="Data Entry Portal" title="CRM Leads" subtitle="Leads, follow-ups, meetings and family discussions.">
      <ResponsiveGrid>
        <BrickStatisticsCard
          title="Leads"
          description="Track every assisted member from enquiry to marriage."
          baseUrl={apiBaseUrl}
          route="crm"
          accentColor={colors.accentAmber}
        />
        <BrickStatisticsCard
          title="Matchmakers"
          description="Staff assigned to branches and members."
          baseUrl={apiBaseUrl}
          route="matchmakers"
          accentColor={colors.accentSapphire}
        />
      </ResponsiveGrid>
    </ScreenContainer>
  );
}

export default function LeadsScreen() {
  return (
    <RequireStaff>
      <LeadsOverview />
    </RequireStaff>
  );
}
