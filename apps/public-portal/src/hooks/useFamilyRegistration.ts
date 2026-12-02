import { useMutation, useQueryClient } from '@tanstack/react-query';
import { useRef, useState } from 'react';
import { identityApi, membersApi } from '@matrimony/api-client';
import { useFormState } from '@matrimony/ui';
import { emptyFamilyRegistration, mapFamilyRegistration } from '../mappers/familyRegistrationMapper';

export function useFamilyRegistration() {
  const queryClient = useQueryClient();
  const form = useFormState(emptyFamilyRegistration);
  const [step, setStep] = useState(0);
  const idempotencyKey = useRef(`family-${Date.now()}`);
  const register = useMutation({
    mutationFn: () => identityApi.registerDependent(form.values.displayName).then((dependent) => membersApi.register(mapFamilyRegistration(form.values, dependent.user.id, idempotencyKey.current))),
    onSuccess: () => queryClient.invalidateQueries().then(() => setStep(3)),
  });
  return { form, step, setStep, register };
}
