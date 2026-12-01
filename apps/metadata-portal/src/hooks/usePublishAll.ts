import { useMutation, useQueryClient } from '@tanstack/react-query';
import { configurationApi, type ConfigurationDocument } from '@matrimony/api-client';

export function usePublishAll(documents: ConfigurationDocument[] | undefined) {
  const queryClient = useQueryClient();
  return useMutation({
    mutationFn: () => Promise.all((documents ?? []).filter((document) => document.hasDraft).map((document) => configurationApi.publish(document.area, document.key))),
    onSuccess: () => queryClient.invalidateQueries(),
  });
}
