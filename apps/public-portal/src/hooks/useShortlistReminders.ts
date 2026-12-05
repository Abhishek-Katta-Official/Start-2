import { useMutation, useQuery } from '@tanstack/react-query';
import { shortlistKeys, shortlistListsApi } from '@matrimony/api-client';
import { useShortlistRefresh } from './useShortlistRefresh';

export function useShortlistReminders() {
  const refresh = useShortlistRefresh();
  const reminders = useQuery({ queryKey: shortlistKeys.reminders(false), queryFn: () => shortlistListsApi.listReminders(false) });
  const complete = useMutation({ mutationFn: (id: string) => shortlistListsApi.completeReminder(id), onSuccess: refresh });
  const dismiss = useMutation({ mutationFn: (id: string) => shortlistListsApi.dismissReminder(id), onSuccess: refresh });
  const cancel = useMutation({ mutationFn: (id: string) => shortlistListsApi.cancelReminder(id), onSuccess: refresh });
  return { reminders, complete, dismiss, cancel, error: reminders.error ?? complete.error ?? dismiss.error ?? cancel.error };
}
