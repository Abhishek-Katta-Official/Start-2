import { colors } from '@matrimony/config';
import { BrickStatisticsCard, ResponsiveGrid, ScreenContainer } from '@matrimony/ui';
import { apiBaseUrl } from '../constants/apiBaseUrl';

export default function LeadsScreen() {
  return (
    <ScreenContainer title="CRM Leads" subtitle="Leads, follow-ups, meetings and family discussions.">
      <ResponsiveGrid>
        <BrickStatisticsCard
          title="Leads"
          description="Track every assisted member from enquiry to marriage."
          baseUrl={apiBaseUrl}
          route="crm"
          accentColor={colors.orange}
        />
        <BrickStatisticsCard
          title="Matchmakers"
          description="Staff assigned to branches and members."
          baseUrl={apiBaseUrl}
          route="matchmakers"
          accentColor={colors.blue}
        />
      </ResponsiveGrid>
    </ScreenContainer>
  );
}
