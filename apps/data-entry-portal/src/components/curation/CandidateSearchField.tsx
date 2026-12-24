import { Notice, TextField, describeError } from '@matrimony/ui';
import type { CandidateSearchFieldProps } from '../../types/CandidateSearchFieldProps';

export function CandidateSearchField({ search }: CandidateSearchFieldProps) {
  const hint = search.totalCount > search.candidates.length ? `Showing ${search.candidates.length} of ${search.totalCount}. Type a name, city or profile number to find others.` : 'Name, city or profile number.';
  return (
    <>
      <TextField label="Find a candidate" value={search.text} onChangeText={search.setText} hint={hint} />
      {search.error && <Notice tone="danger" title={describeError(search.error) ?? ''} />}
    </>
  );
}
