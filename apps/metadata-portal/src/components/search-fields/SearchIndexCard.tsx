import { ActionRow, FormCard, Notice } from '@matrimony/ui';
import { useSearchIndex } from '../../hooks/useSearchIndex';
import { describeIndexHealth } from '../../mappers/searchFieldSettingsMapper';

export function SearchIndexCard() {
  const index = useSearchIndex();
  return (
    <FormCard title="Search index" subtitle={describeIndexHealth(index.health.data)}>
      {index.rebuild.error && <Notice tone="danger" title={index.rebuild.error} />}
      <ActionRow actions={[{ label: index.rebuild.isBusy ? 'Rebuilding…' : 'Rebuild from profiles', onPress: index.start, variant: 'secondary' }]} />
    </FormCard>
  );
}
