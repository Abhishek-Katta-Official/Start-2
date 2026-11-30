import { colors } from '@matrimony/config';
import { BrickStatisticsCard, InfoCard, ResponsiveGrid, ScreenContainer } from '@matrimony/ui';
import { apiBaseUrl } from '../constants/apiBaseUrl';

export default function PortalSettingsScreen() {
  return (
    <ScreenContainer overline="Metadata Portal" title="Portal Settings" subtitle="Branding, navigation and enabled features for each portal.">
      <ResponsiveGrid>
        <InfoCard title="Public Portal" description="Landing content, enabled matchmaking paths and visible modules." accentColor={colors.accentSapphire} />
        <InfoCard title="Data Entry Portal" description="Form layouts, required fields and verification steps." accentColor={colors.accentAmber} />
        <BrickStatisticsCard
          title="Notifications"
          description="Email, SMS and WhatsApp templates."
          baseUrl={apiBaseUrl}
          route="notifications"
          accentColor={colors.accentEmerald}
        />
      </ResponsiveGrid>
    </ScreenContainer>
  );
}
