import { colors } from '@matrimony/config';
import { BrickStatisticsCard, ResponsiveGrid, ScreenContainer } from '@matrimony/ui';
import { apiBaseUrl } from '../constants/apiBaseUrl';

export default function PlansScreen() {
  return (
    <ScreenContainer overline="Metadata Portal" title="Plans and Feature Gates" subtitle="Plans from Free to Luxury and the features each plan unlocks.">
      <ResponsiveGrid>
        <BrickStatisticsCard
          title="Subscriptions"
          description="Plans and bureau service subscriptions."
          baseUrl={apiBaseUrl}
          route="subscriptions"
          accentColor={colors.success}
        />
        <BrickStatisticsCard
          title="Payments"
          description="Razorpay and Stripe transactions."
          baseUrl={apiBaseUrl}
          route="payments"
          accentColor={colors.accentSapphire}
        />
      </ResponsiveGrid>
    </ScreenContainer>
  );
}
