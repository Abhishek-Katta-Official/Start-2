import { useFormState } from '@matrimony/ui';
import { emptyShortlistListForm, mapShortlistListRequest } from '../mappers/shortlistFormMapper';
import type { ShortlistListFormValues } from '../types/forms/ShortlistListFormValues';

export function useCreateShortlistForm(onCreate: (body: ReturnType<typeof mapShortlistListRequest>) => void) {
  const form = useFormState<ShortlistListFormValues>(emptyShortlistListForm);
  return { form, submit: () => onCreate(mapShortlistListRequest(form.values)) };
}
