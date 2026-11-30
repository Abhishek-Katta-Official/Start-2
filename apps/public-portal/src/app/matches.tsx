import { colors } from '@matrimony/config';
import { BrickStatisticsCard, ResponsiveGrid, ScreenContainer } from '@matrimony/ui';
import { apiBaseUrl } from '../constants/apiBaseUrl';

export default function MatchesScreen() {
  return (
    <ScreenContainer title="Matches" subtitle="Personalized recommendations from the match engine.">
      <ResponsiveGrid>
        <BrickStatisticsCard
          title="Recommendations"
          description="Hard filters, compatibility score and horoscope match."
          baseUrl={apiBaseUrl}
          route="matching"
          accentColor={colors.purple}
        />
        <BrickStatisticsCard
          title="Shortlist"
          description="Profiles you saved for later."
          baseUrl={apiBaseUrl}
          route="shortlists"
          accentColor={colors.blue}
        />
        <BrickStatisticsCard
          title="Saved Searches"
          description="Searches you can run again."
          baseUrl={apiBaseUrl}
          route="search"
          accentColor={colors.teal}
        />
      </ResponsiveGrid>
    </ScreenContainer>
  );
}
