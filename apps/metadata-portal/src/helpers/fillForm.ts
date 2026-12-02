import type { FormState } from '@matrimony/ui';

export const fillForm = <TValues extends object>(form: FormState<TValues>, values: TValues) =>
  (Object.keys(values) as (keyof TValues)[]).forEach((key) => form.bind(key)(values[key]));
