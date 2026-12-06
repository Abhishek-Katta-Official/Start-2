import { useState } from 'react';
import { useFormState } from '@matrimony/ui';
import { createIdempotencyKey } from '../helpers/createIdempotencyKey';
import { emptyTenantForm, mapCreateTenantRequest } from '../mappers/newTenantMapper';
import type { TenantsScreen } from '../types/TenantsScreen';

export function useNewTenantForm(view: TenantsScreen) {
  const form = useFormState(emptyTenantForm);
  const [idempotencyKey, setIdempotencyKey] = useState(createIdempotencyKey);
  const submit = () => view.mutations.create.mutate(mapCreateTenantRequest(form.values, idempotencyKey), { onSuccess: (tenant) => { setIdempotencyKey(createIdempotencyKey()); view.select(tenant.id); } });
  return { form, submit };
}
