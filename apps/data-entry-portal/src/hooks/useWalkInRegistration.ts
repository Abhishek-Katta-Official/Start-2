import { useMutation, useQueryClient } from '@tanstack/react-query';
import { useFormState } from '@matrimony/ui';
import { openMember } from '../helpers/openMember';
import { registerWalkIn } from '../helpers/registerWalkIn';
import { emptyWalkIn, withBureauDefaults } from '../mappers/walkInMapper';
import { useBureauDirectory } from './useBureauDirectory';

export function useWalkInRegistration() {
  const queryClient = useQueryClient();
  const form = useFormState(emptyWalkIn);
  const bureau = useBureauDirectory();
  const values = withBureauDefaults(form.values, bureau);
  const register = useMutation({
    mutationFn: () => registerWalkIn(values),
    onSuccess: (registered) => (registered.isExisting ? undefined : queryClient.invalidateQueries().then(() => openMember(registered.user.id))),
  });
  return { form, bureau, values, register };
}
