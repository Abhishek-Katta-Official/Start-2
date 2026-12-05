import { ChoiceChips, FormCard } from '@matrimony/ui';
import { shortlistOptions } from '../../constants/shortlistOptions';
import { fromHumanized } from '../../helpers/fromHumanized';
import { toHumanizedOptions } from '../../helpers/toHumanizedOptions';
import { toHumanizedSelection } from '../../helpers/toHumanizedSelection';
import type { ShortlistFiltersProps } from '../../types/ShortlistFiltersProps';

export function ShortlistFilters({ query, tags, onChange }: ShortlistFiltersProps) {
  const selectedTag = tags.find((tag) => tag.id === query.tagId);
  return (
    <FormCard title="Filter and sort">
      <ChoiceChips label="Priority" options={toHumanizedOptions(shortlistOptions.priorities)} selected={toHumanizedSelection(query.priority)} onChange={(next) => onChange('priority', fromHumanized(shortlistOptions.priorities, next))} />
      <ChoiceChips label="Review status" options={toHumanizedOptions(shortlistOptions.reviewStatuses)} selected={toHumanizedSelection(query.reviewStatus)} onChange={(next) => onChange('reviewStatus', fromHumanized(shortlistOptions.reviewStatuses, next))} />
      <ChoiceChips label="Tag" options={tags.map((tag) => tag.name)} selected={selectedTag ? [selectedTag.name] : []} onChange={(next) => onChange('tagId', tags.find((tag) => next.includes(tag.name))?.id ?? null)} />
      <ChoiceChips label="Sort by" options={toHumanizedOptions(shortlistOptions.sorts)} selected={toHumanizedSelection(query.sort)} onChange={(next) => onChange('sort', fromHumanized(shortlistOptions.sorts, next))} />
    </FormCard>
  );
}
