import { useMutation } from '@tanstack/react-query';
import { shortlistListsApi } from '@matrimony/api-client';
import { useFormState } from '@matrimony/ui';
import { emptyShortlistReminderForm, mapShortlistReminderRequest } from '../mappers/shortlistFormMapper';
import { useShortlistRefresh } from './useShortlistRefresh';

export function useScheduleReminder(itemId: string) {
  const refresh = useShortlistRefresh();
  const form = useFormState(emptyShortlistReminderForm);
  const schedule = useMutation({ mutationFn: () => shortlistListsApi.createReminder(itemId, mapShortlistReminderRequest(form.values)), onSuccess: refresh });
  return { form, schedule };
}
