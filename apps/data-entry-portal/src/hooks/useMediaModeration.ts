import { useQuery, useQueryClient } from '@tanstack/react-query';
import { profileModerationApi } from '@matrimony/api-client';
import { useAsyncAction } from '@matrimony/ui';
import { useRejection } from './useRejection';

export function useMediaModeration() {
  const client = useQueryClient();
  const photos = useQuery({ queryKey: ['moderation', 'photos'], queryFn: profileModerationApi.listPhotoQueue });
  const documents = useQuery({ queryKey: ['moderation', 'documents'], queryFn: profileModerationApi.listDocumentQueue });
  const action = useAsyncAction();
  const run = (work: () => Promise<unknown>) => action.run(() => work().then(() => client.invalidateQueries({ queryKey: ['moderation'] })));
  return { photos, documents, action, run, rejection: useRejection() };
}
