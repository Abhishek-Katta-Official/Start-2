import { colors } from '@matrimony/config';
import { InfoCard, ResponsiveGrid, ScreenContainer } from '@matrimony/ui';

export default function MasterDataScreen() {
  return (
    <ScreenContainer overline="Metadata Portal" title="Master Data" subtitle="Lookup lists used by forms and filters in both portals.">
      <ResponsiveGrid>
        <InfoCard title="Religions and Castes" description="Values for profile forms and search filters." accentColor={colors.accentPlum} />
        <InfoCard title="Languages" description="Mother tongue and spoken languages." accentColor={colors.accentSapphire} />
        <InfoCard title="Education and Occupations" description="Degrees, fields and job categories." accentColor={colors.accentEmerald} />
        <InfoCard title="Locations" description="Countries, states and cities." accentColor={colors.accentAmber} />
      </ResponsiveGrid>
    </ScreenContainer>
  );
}
