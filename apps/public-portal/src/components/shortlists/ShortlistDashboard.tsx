import { router, type Href } from 'expo-router';
import { ActivityIndicator } from 'react-native';
import { colors } from '@matrimony/config';
import { Notice, ResponsiveGrid, describeError } from '@matrimony/ui';
import { useShortlistLists } from '../../hooks/useShortlistLists';
import { CreateShortlistForm } from './CreateShortlistForm';
import { ShortlistListCard } from './ShortlistListCard';
import { UpcomingReminders } from './UpcomingReminders';

export function ShortlistDashboard() {
  const { lists, create, archive, restore, remove, error } = useShortlistLists();
  return (
    <>
      {lists.isPending && <ActivityIndicator color={colors.primary} />}
      {error && <Notice tone="danger" title={describeError(error) ?? ''} />}
      <ResponsiveGrid>
        {lists.data?.map((summary) => (
          <ShortlistListCard
            key={summary.id}
            summary={summary}
            onOpen={(id) => router.push(`/shortlists/${id}` as Href)}
            onArchive={archive.mutate}
            onRestore={restore.mutate}
            onDelete={remove.mutate}
          />
        ))}
      </ResponsiveGrid>
      <CreateShortlistForm onCreate={create.mutate} />
      <UpcomingReminders />
    </>
  );
}
