import { useMutation, useQueryClient } from '@tanstack/react-query';
import { useFormState, useMemberFields } from '@matrimony/ui';
import { openMember } from '../helpers/openMember';
import { registerWalkIn } from '../helpers/registerWalkIn';
import { emptyWalkIn, withBureauDefaults } from '../mappers/walkInMapper';
import { useBureauDirectory } from './useBureauDirectory';
import { useRegistrationSources } from './useRegistrationSources';

export function useWalkInRegistration() {
  const queryClient = useQueryClient();
  const form = useFormState(emptyWalkIn);
  const bureau = useBureauDirectory();
  const values = withBureauDefaults(form.values, bureau);
  const register = useMutation({
    mutationFn: () => registerWalkIn(values),
    onSuccess: (registered) => (registered.isExisting ? undefined : queryClient.invalidateQueries().then(() => openMember(registered.user.id))),
  });
  return { form, bureau, values, register, sources: useRegistrationSources(), field: useMemberFields(bureau.branches.find((branch) => branch.id === values.branchId)?.tenantId, values.branchId || null) };
}
