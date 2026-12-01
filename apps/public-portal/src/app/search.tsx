import { ScreenContainer, useFormState } from '@matrimony/ui';
import { RequireSession } from '../components/RequireSession';
import { SearchFilters } from '../components/search/SearchFilters';
import { SearchResults } from '../components/search/SearchResults';
import { useMyProfile } from '../hooks/useMyProfile';
import { useProfileSearch } from '../hooks/useProfileSearch';
import { mapSearchForm, mapSearchRequest } from '../mappers/searchFormMapper';

function SearchPanel() {
  const form = useFormState(mapSearchForm(useMyProfile().data));
  const search = useProfileSearch();
  return (
    <>
      <SearchFilters form={form} onSearch={() => search.mutate(mapSearchRequest(form.values))} />
      <SearchResults search={search} />
    </>
  );
}

export default function SearchScreen() {
  return (
    <ScreenContainer overline="Phase 2 · Path A" title="Search" subtitle="Filter published, verified profiles.">
      <RequireSession>
        <SearchPanel />
      </RequireSession>
    </ScreenContainer>
  );
}
