import { ScreenContainer } from '@matrimony/ui';
import { RequirePlatformAdmin } from '../components/RequirePlatformAdmin';
import { SearchFieldSettingsPanel } from '../components/search-fields/SearchFieldSettingsPanel';

export default function SearchFieldsScreen() {
  return (
    <ScreenContainer overline="Search" title="Search filters" subtitle="Which filters members and staff can search by, their labels, operators and limits, per platform, bureau and branch, plus the health of the search index.">
      <RequirePlatformAdmin>
        <SearchFieldSettingsPanel />
      </RequirePlatformAdmin>
    </ScreenContainer>
  );
}
