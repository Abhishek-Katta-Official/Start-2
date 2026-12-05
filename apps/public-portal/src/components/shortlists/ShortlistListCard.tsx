import { ActionRow, FormCard } from '@matrimony/ui';
import { describeShortlistMeta } from '../../mappers/shortlistMapper';
import type { ShortlistListCardProps } from '../../types/ShortlistListCardProps';

export function ShortlistListCard({ summary, onOpen, onArchive, onRestore, onDelete }: ShortlistListCardProps) {
  const isArchived = summary.status === 'Archived';
  return (
    <FormCard title={summary.name} subtitle={describeShortlistMeta(summary)}>
      <ActionRow
        actions={[
          { label: 'Open', onPress: () => onOpen(summary.id) },
          ...(summary.isDefault
            ? []
            : [
                isArchived
                  ? { label: 'Restore', onPress: () => onRestore(summary.id), variant: 'secondary' as const }
                  : { label: 'Archive', onPress: () => onArchive(summary.id), variant: 'secondary' as const },
                { label: 'Delete', onPress: () => onDelete(summary.id), variant: 'ghost' as const },
              ]),
        ]}
      />
    </FormCard>
  );
}
