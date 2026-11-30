import { colors } from '@matrimony/config';
import { InfoCard, ResponsiveGrid, ScreenContainer } from '@matrimony/ui';

export default function MasterDataScreen() {
  return (
    <ScreenContainer title="Master Data" subtitle="Lookup lists used by forms and filters in both portals.">
      <ResponsiveGrid>
        <InfoCard title="Religions and Castes" description="Values for profile forms and search filters." accentColor={colors.purple} />
        <InfoCard title="Languages" description="Mother tongue and spoken languages." accentColor={colors.blue} />
        <InfoCard title="Education and Occupations" description="Degrees, fields and job categories." accentColor={colors.teal} />
        <InfoCard title="Locations" description="Countries, states and cities." accentColor={colors.orange} />
      </ResponsiveGrid>
    </ScreenContainer>
  );
}
