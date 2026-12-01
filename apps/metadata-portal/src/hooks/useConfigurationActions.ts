import { useMutation, useQueryClient } from '@tanstack/react-query';
import { configurationApi } from '@matrimony/api-client';

export function useConfigurationActions<TContent>(area: string, key: string) {
  const queryClient = useQueryClient();
  const refresh = () => queryClient.invalidateQueries();
  const saveDraft = useMutation({ mutationFn: (content: TContent) => configurationApi.saveDraft(area, key, content), onSuccess: refresh });
  const publish = useMutation({ mutationFn: () => configurationApi.publish(area, key), onSuccess: refresh });
  const discard = useMutation({ mutationFn: () => configurationApi.discard(area, key), onSuccess: refresh });
  return { saveDraft, publish, discard, error: saveDraft.error ?? publish.error ?? discard.error };
}
