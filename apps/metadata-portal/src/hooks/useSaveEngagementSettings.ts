import { useMutation, useQueryClient } from '@tanstack/react-query';
import { interestsApi, shortlistsApi } from '@matrimony/api-client';
import { mapInterestSettingsRequest, mapShortlistSettingsRequest } from '../mappers/engagementFormMapper';
import type { EngagementFormValues } from '../types/forms/EngagementFormValues';

const saveBoth = (values: EngagementFormValues) =>
  Promise.all([interestsApi.saveSettings(mapInterestSettingsRequest(values)), shortlistsApi.saveSettings(mapShortlistSettingsRequest(values))]);

export function useSaveEngagementSettings() {
  const queryClient = useQueryClient();
  return useMutation({ mutationFn: saveBoth, onSuccess: () => queryClient.invalidateQueries({ queryKey: ['engagement'] }) });
}
